using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Characters.CRUD;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;

namespace Degenesis.UI.Blazor.Components.Pages.Characters.Dashboard;

public partial class CultureLogoModal
{
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = null!;
    [Parameter] public CultureDto Culture { get; set; } = null!;

    private IBrowserFile? _logoFile;
    private string? _previewUrl;

    private string ApiRoot => new Uri(Client!.BaseAddress!, "..").GetLeftPart(UriPartial.Authority);
    private string _cacheBuster = Guid.NewGuid().ToString("N");

    private string? CurrentLogoUrl =>
        Culture.LogoName is null ? null : $"{ApiRoot}/culture-images/{Culture.LogoName}?v={_cacheBuster}";

    protected override async Task OnAuthenticatedInitializedAsync()
    {
        await base.OnAuthenticatedInitializedAsync();
        _previewUrl = CurrentLogoUrl;
        StateHasChanged();
    }

    private async Task OnLogoSelected(IBrowserFile file)
    {
        if (file is null)
        {
            _logoFile = null;
            _previewUrl = CurrentLogoUrl;
            return;
        }

        if (file.Size > 2 * 1024 * 1024)
        {
            Snackbar.Add("Logo too large (max 2 MB)", Severity.Warning);
            _logoFile = null;
            _previewUrl = CurrentLogoUrl;
            return;
        }

        byte[] bytes;
        using (var ms = new MemoryStream())
        {
            await file.OpenReadStream(2 * 1024 * 1024).CopyToAsync(ms);
            bytes = ms.ToArray();
        }

        _logoFile = file;
        _previewUrl = $"data:{file.ContentType};base64,{Convert.ToBase64String(bytes)}";
    }

    private async Task UploadLogo()
    {
        if (_logoFile is null || Client is null)
            return;

        using var content = new MultipartFormDataContent();
        using var fileStream = _logoFile.OpenReadStream(2 * 1024 * 1024);
        using var streamContent = new StreamContent(fileStream);
        streamContent.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue(_logoFile.ContentType);
        content.Add(streamContent, "file", _logoFile.Name);

        var response = await Client.PostAsync($"/cultures/{Culture.Id}/logo", content);
        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
            return;
        }

        Culture.LogoName = $"{Culture.Id}.png";
        _cacheBuster = Guid.NewGuid().ToString("N");
        _previewUrl = CurrentLogoUrl;
        Snackbar.Add("Logo updated", Severity.Success);
        MudDialog.Close(DialogResult.Ok(true));
    }

    private async Task ConfirmRemoveLogo()
    {
        var parameters = new DialogParameters<ConfirmationDialog>
        {
            { "ContentText", "Remove logo ?" }
        };

        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small };

        var dialog = await DialogService.ShowAsync<ConfirmationDialog>("Confirm", parameters, options);
        var result = await dialog.Result;

        if (result is not null && !result.Canceled)
            await RemoveLogo();
    }

    private async Task RemoveLogo()
    {
        var response = await Client!.DeleteAsync($"/cultures/{Culture.Id}/logo");
        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
            return;
        }

        Culture.LogoName = null;
        Snackbar.Add("Logo removed", Severity.Success);
        MudDialog.Close(DialogResult.Ok(true));
    }

    private void Cancel() => MudDialog.Cancel();
}
