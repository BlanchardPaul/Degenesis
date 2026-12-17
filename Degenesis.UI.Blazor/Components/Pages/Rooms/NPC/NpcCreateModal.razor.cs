
using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.NPCs;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Degenesis.UI.Blazor.Components.Pages.Rooms.NPC;

public partial class NpcCreateModal
{
    [CascadingParameter]
    private IMudDialogInstance MudDialog { get; set; } = null!;

    [Parameter]
    public Guid IdRoom { get; set; }

    private NPCDto NPC { get; set; } = new();

    private async Task SaveNPC()
    {
        NPC.IdRoom = IdRoom;

        var response = await Client!.PostAsJsonAsync($"/npcs/room/{IdRoom}", NPC);

        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content
                .ReadFromJsonAsync<Result<object>>();

            Snackbar.Add(
                result?.Error ?? "Unknown error",
                Severity.Error);

            return;
        }

        Snackbar.Add("NPC created successfully.", Severity.Success);

        MudDialog.Close(DialogResult.Ok(true));
    }

    private void Cancel() => MudDialog.Cancel();
}
