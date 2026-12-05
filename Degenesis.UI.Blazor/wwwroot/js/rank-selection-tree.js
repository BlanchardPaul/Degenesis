const trees = new WeakMap();
const svgNamespace = "http://www.w3.org/2000/svg";
const nodeGap = 24;

function drawTree(container, links) {
    const graph = container.querySelector(".rank-selection-tree");
    const svg = graph.querySelector(".rank-selection-tree-edges");
    const levels = [...graph.querySelectorAll(".rank-selection-tree-level")];
    const linkById = new Map(links.map(link => [link.id.toLowerCase(), link]));
    const centers = new Map();

    for (const level of levels) {
        const levelRect = level.getBoundingClientRect();
        const items = [...level.querySelectorAll("[data-rank-id]")].map(node => {
            node.style.transform = "";
            const rect = node.getBoundingClientRect();
            return {
                id: node.dataset.rankId.toLowerCase(),
                node,
                width: rect.width,
                baseCenter: rect.left + rect.width / 2 - levelRect.left,
                center: 0
            };
        });
        const siblingGroups = new Map();

        for (const item of items) {
            const parents = (linkById.get(item.id)?.parents ?? [])
                .map(parentId => parentId.toLowerCase())
                .filter(parentId => centers.has(parentId))
                .sort();

            if (parents.length === 0) {
                item.center = item.baseCenter;
                continue;
            }

            const parentCenter = parents.reduce((sum, parentId) => sum + centers.get(parentId), 0) / parents.length;
            item.center = parentCenter;
            const groupKey = parents.join("|");
            if (!siblingGroups.has(groupKey)) siblingGroups.set(groupKey, { center: parentCenter, items: [] });
            siblingGroups.get(groupKey).items.push(item);
        }

        for (const group of siblingGroups.values()) {
            if (group.items.length < 2) continue;

            group.items.sort((left, right) => left.baseCenter - right.baseCenter);
            const totalWidth = group.items.reduce((sum, item) => sum + item.width, 0) + nodeGap * (group.items.length - 1);
            let left = group.center - totalWidth / 2;
            for (const item of group.items) {
                item.center = left + item.width / 2;
                left += item.width + nodeGap;
            }
        }

        const orderedItems = [...items].sort((left, right) => left.center - right.center);
        for (let index = 1; index < orderedItems.length; index++) {
            const previous = orderedItems[index - 1];
            const current = orderedItems[index];
            current.center = Math.max(current.center, previous.center + previous.width / 2 + nodeGap + current.width / 2);
        }

        for (const item of items) {
            item.node.style.transform = `translateX(${item.center - item.baseCenter}px)`;
            centers.set(item.id, level.offsetLeft + item.center);
        }
    }

    const graphRect = graph.getBoundingClientRect();
    const width = Math.max(graph.scrollWidth, graph.clientWidth);
    const height = Math.max(graph.scrollHeight, graph.clientHeight);
    const nodeRects = new Map(
        [...graph.querySelectorAll("[data-rank-id]")]
            .map(node => [node.dataset.rankId.toLowerCase(), node.getBoundingClientRect()])
    );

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

            const startX = parentRect.left + parentRect.width / 2 - graphRect.left;
            const startY = parentRect.bottom - graphRect.top;
            const endX = childRect.left + childRect.width / 2 - graphRect.left;
            const endY = childRect.top - graphRect.top;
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
