using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Degenesis.UI.Blazor.Components.Pages.Users;

public partial class EditUserRoleDialog
{
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = null!;
    [Parameter] public string CurrentRole { get; set; } = string.Empty;

    private HashSet<string> _selectedRoles = [];

    protected override void OnInitialized()
    {
        _selectedRoles = CurrentRole
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .ToHashSet(StringComparer.Ordinal);
    }

    private void OnSelectedRolesChanged(IEnumerable<string> roles) => _selectedRoles = roles.ToHashSet(StringComparer.Ordinal);

    private void Save() => MudDialog.Close(DialogResult.Ok(_selectedRoles.ToArray()));

    private void Cancel() => MudDialog.Cancel();
}
