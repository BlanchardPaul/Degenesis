const trees = new WeakMap();
const svgNamespace = "http://www.w3.org/2000/svg";
const nodeGap = 24;

function drawTree(container, links) {
    const graph = container.querySelector(".rank-selection-tree");
    const svg = graph?.querySelector(".rank-selection-tree-edges");
    if (!graph || !svg) return;

    const levels = [...graph.querySelectorAll(".rank-selection-tree-level")]
        .map(level => [...level.querySelectorAll("[data-rank-id]")]
            .map(node => {
                node.style.transform = "";
                const rect = node.getBoundingClientRect();
                return {
                    id: node.dataset.rankId.toLowerCase(),
                    node,
                    width: rect.width,
                    baseCenter: rect.left + rect.width / 2
                };
            }));
    const items = levels.flat();
    if (items.length === 0) return;

    const itemById = new Map(items.map(item => [item.id, item]));
    const levelById = new Map(levels.flatMap((level, index) => level.map(item => [item.id, index])));
    const linksById = new Map(links.map(link => [link.id.toLowerCase(), link.parents.map(id => id.toLowerCase())]));
    const primaryParentById = new Map();
    const childrenById = new Map(items.map(item => [item.id, []]));

    for (const item of items) {
        const candidateParents = (linksById.get(item.id) ?? [])
            .filter(parentId => itemById.has(parentId) && levelById.get(parentId) < levelById.get(item.id))
            .sort((leftId, rightId) => {
                const depthDifference = levelById.get(rightId) - levelById.get(leftId);
                if (depthDifference !== 0) return depthDifference;
                const childCountDifference = childrenById.get(leftId).length - childrenById.get(rightId).length;
                if (childCountDifference !== 0) return childCountDifference;
                const leftNode = itemById.get(leftId).node;
                const rightNode = itemById.get(rightId).node;
                return leftNode.compareDocumentPosition(rightNode) & Node.DOCUMENT_POSITION_FOLLOWING ? -1 : 1;
            });

        if (candidateParents.length === 0) continue;
        const parentId = candidateParents[0];
        primaryParentById.set(item.id, parentId);
        childrenById.get(parentId).push(item.id);
    }

    const compareChildren = (leftId, rightId) => {
        const left = itemById.get(leftId);
        const right = itemById.get(rightId);
        const levelDifference = levelById.get(leftId) - levelById.get(rightId);
        if (levelDifference !== 0) return levelDifference;
        return left.node.compareDocumentPosition(right.node) & Node.DOCUMENT_POSITION_FOLLOWING ? -1 : 1;
    };

    for (const childIds of childrenById.values()) childIds.sort(compareChildren);

    const subtreeWidths = new Map();
    const measureSubtree = (id, visiting = new Set()) => {
        if (subtreeWidths.has(id)) return subtreeWidths.get(id);
        if (visiting.has(id)) return itemById.get(id).width;

        visiting.add(id);
        const childWidths = childrenById.get(id).map(childId => measureSubtree(childId, visiting));
        visiting.delete(id);

        const childrenWidth = childWidths.reduce((sum, width) => sum + width, 0)
            + nodeGap * Math.max(0, childWidths.length - 1);
        const width = Math.max(itemById.get(id).width, childrenWidth);
        subtreeWidths.set(id, width);
        return width;
    };

    const roots = items.map(item => item.id).filter(id => !primaryParentById.has(id));
    for (const rootId of roots) measureSubtree(rootId);
    roots.sort((leftId, rightId) => {
        const widthDifference = subtreeWidths.get(rightId) - subtreeWidths.get(leftId);
        if (widthDifference !== 0) return widthDifference;
        return itemById.get(leftId).node.compareDocumentPosition(itemById.get(rightId).node) & Node.DOCUMENT_POSITION_FOLLOWING ? -1 : 1;
    });

    const positions = new Map();
    const placeSubtree = (id, left) => {
        const item = itemById.get(id);
        const subtreeWidth = subtreeWidths.get(id) ?? item.width;
        positions.set(id, left + subtreeWidth / 2);

        const childIds = childrenById.get(id);
        const childrenWidth = childIds.reduce((sum, childId) => sum + (subtreeWidths.get(childId) ?? itemById.get(childId).width), 0)
            + nodeGap * Math.max(0, childIds.length - 1);
        let childLeft = left + (subtreeWidth - childrenWidth) / 2;
        for (const childId of childIds) {
            placeSubtree(childId, childLeft);
            childLeft += (subtreeWidths.get(childId) ?? itemById.get(childId).width) + nodeGap;
        }
    };

    const treeWidth = roots.reduce((sum, id) => sum + (subtreeWidths.get(id) ?? itemById.get(id).width), 0)
        + nodeGap * Math.max(0, roots.length - 1);
    const availableWidth = Math.max(container.clientWidth, treeWidth + nodeGap * 2);
    graph.style.width = `${availableWidth}px`;
    const graphRect = graph.getBoundingClientRect();
    for (const item of items) item.baseCenter = item.node.getBoundingClientRect().left + item.width / 2;

    let rootLeft = (availableWidth - treeWidth) / 2;
    for (const rootId of roots) {
        placeSubtree(rootId, rootLeft);
        rootLeft += (subtreeWidths.get(rootId) ?? itemById.get(rootId).width) + nodeGap;
    }

    const widestLevel = levels.reduce((widest, level) => level.length > widest.length ? level : widest, []);
    const widestLevelLeft = Math.min(...widestLevel.map(item => positions.get(item.id) - item.width / 2));
    const horizontalOffset = -widestLevelLeft;

    for (const item of items) {
        const targetCenter = positions.get(item.id) + horizontalOffset;
        const baseCenter = item.baseCenter - graphRect.left;
        item.node.style.transform = `translateX(${targetCenter - baseCenter}px)`;
    }

    const nodeRects = new Map(items.map(item => [item.id, item.node.getBoundingClientRect()]));
    const positionedGraphRect = graph.getBoundingClientRect();
    const width = Math.max(availableWidth, ...[...nodeRects.values()].map(rect => rect.right - positionedGraphRect.left + nodeGap));
    const height = Math.max(graph.clientHeight, ...[...nodeRects.values()].map(rect => rect.bottom - positionedGraphRect.top + nodeGap));

    svg.replaceChildren();
    svg.setAttribute("viewBox", `0 0 ${width} ${height}`);
    svg.setAttribute("width", width);
    svg.setAttribute("height", height);
    svg.style.width = `${width}px`;
    svg.style.height = `${height}px`;

    for (const link of links) {
        const childRect = nodeRects.get(link.id.toLowerCase());
        if (!childRect) continue;

        for (const parentId of link.parents) {
            const parentRect = nodeRects.get(parentId.toLowerCase());
            if (!parentRect) continue;

            const startX = parentRect.left + parentRect.width / 2 - positionedGraphRect.left;
            const startY = parentRect.bottom - positionedGraphRect.top;
            const endX = childRect.left + childRect.width / 2 - positionedGraphRect.left;
            const endY = childRect.top - positionedGraphRect.top;
            const middleY = startY + (endY - startY) / 2;
            const path = document.createElementNS(svgNamespace, "path");
            path.setAttribute("d", `M ${startX} ${startY} C ${startX} ${middleY}, ${endX} ${middleY}, ${endX} ${endY}`);
            path.setAttribute("class", "rank-selection-tree-edge");
            svg.appendChild(path);
        }
    }
}

export function updateRankSelectionTree(container, links) {
    let tree = trees.get(container);
    if (!tree) {
        tree = { links, resizeObserver: new ResizeObserver(() => drawTree(container, tree.links)) };
        trees.set(container, tree);
        tree.resizeObserver.observe(container);
    }

    tree.links = links;
    drawTree(container, links);
}

export function disposeRankSelectionTree(container) {
    const tree = trees.get(container);
    if (!tree) return;

    tree.resizeObserver.disconnect();
    trees.delete(container);
}
