using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Characters.CRUD;
using Degenesis.Shared.DTOs.Characters.Display;
using Degenesis.UI.Blazor.Components.Pages.Rooms.Character.Modals;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Degenesis.UI.Blazor.Components.Pages.Rooms.Character;

public partial class RoomCharacterSheet
{
    [Parameter] public CharacterDisplayDto? Character { get; set; }

    private Guid? _selectedPotentialId;
    private string _avatarVersion = Guid.NewGuid().ToString("N");
    private CharacterDisplayDto? _lastAvatarCharacter;
    private string ApiRoot => PublicApiRoot;
    private string? CharacterAvatarUrl => Character?.AvatarName is null || Client?.BaseAddress is null
        ? null
        : $"{ApiRoot}/character-avatars/{Character.AvatarName}?v={_avatarVersion}";

    private string CultLogoBackgroundStyle => GetLogoBackgroundStyle(Character?.Cult?.LogoName, "cult-logos");
    private string CultureLogoBackgroundStyle => GetLogoBackgroundStyle(Character?.Culture?.LogoName, "culture-images");
    private string ConceptLogoBackgroundStyle => GetLogoBackgroundStyle(Character?.Concept?.LogoName, "concept-images");

    private void TogglePotentialDetails(Guid potentialId)
    {
        _selectedPotentialId = _selectedPotentialId == potentialId ? null : potentialId;
    }

    private void ClosePotentialDetails()
    {
        _selectedPotentialId = null;
    }

    private string GetLogoBackgroundStyle(string? logoName, string folder)
    {
        const string containerStyle = "flex:1 1 0; min-width:0; min-height:150px; padding:8px; box-sizing:border-box; background-repeat:no-repeat; background-position:center; background-size:contain;";
        if (logoName is null || Client?.BaseAddress is null)
            return containerStyle;

        var logoUrl = $"{ApiRoot}/{folder}/{Uri.EscapeDataString(logoName)}";
        return $"{containerStyle} background-image:url('{logoUrl}');";
    }

    protected override void OnParametersSet()
    {
        if (!ReferenceEquals(Character, _lastAvatarCharacter))
        {
            _lastAvatarCharacter = Character;
            _avatarVersion = Guid.NewGuid().ToString("N");
        }
    }

    private bool IsSkillDisabled(CharacterSkillDisplayDto characterSkill)
    {
        if (Character is null)
            return false;

        if (characterSkill.Name == "PRIMAL" && Character.IsFocusOriented)
            return true;

        if (characterSkill.Name == "FOCUS" && !Character.IsFocusOriented)
            return true;

        var opposingSkillName = GetOpposingSkillName(characterSkill.Name);
        return opposingSkillName is not null &&
               Character.Skills.First(s => s.Name == opposingSkillName).Level > 0;
    }

    private static string? GetOpposingSkillName(string skillName) => skillName switch
    {
        "FAITH" => "WILLPOWER",
        "WILLPOWER" => "FAITH",
        "FOCUS" => "PRIMAL",
        "PRIMAL" => "FOCUS",
        _ => null
    };

    private async Task OpenAvatarDialog()
    {
        if (Character is null)
        {
            Snackbar.Add("No character loaded.", Severity.Warning);
            return;
        }

        var parameters = new DialogParameters { { "Character", Character } };
        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small, FullWidth = true, BackdropClick = false };
        var dialog = await DialogService.ShowAsync<CharacterAvatarModal>("Character avatar", parameters, options);
        var result = await dialog.Result;

        if (result is not null && !result.Canceled)
        {
            _avatarVersion = Guid.NewGuid().ToString("N");
        }
    }

    private async Task OpenEditInfosDialog()
    {
        if (Character is null)
        {
            Snackbar.Add("No character loaded.", Severity.Warning);
            return;
        }
        var parameters = new DialogParameters
            {
                { "RoomId", Character.IdRoom },
                { "CharacterInfos", new CharacterBasicInfosEditDto
                    {
                        Id = Character.Id,
                        Name = Character.Name,
                        Age = Character.Age,
                        Height = Character.Height,
                        Weight = Character.Weight,
                        Sex = Character.Sex,
                        IsFocusOriented = Character.IsFocusOriented
                    }
                }
            };

        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Medium, FullWidth = true, BackdropClick = false };

        var dialog = await DialogService.ShowAsync<CharacterEditInfosModal>("Edit Basic infos", parameters, options);
        var result = await dialog.Result;

        if (result is not null && !result.Canceled)
            Snackbar.Add("Character infos updated", Severity.Success);
    }

    private string GetCharacterRankEditUrl(Guid characterId)
        => $"/character-rank-edit/{characterId}?roomId={Character?.IdRoom}";

    private async Task OpenAddPotentialDialog()
    {
        if (Character is null)
        {
            Snackbar.Add("No character loaded.", Severity.Warning);
            return;
        }

        var parameters = new DialogParameters { { "Character", Character } };

        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.ExtraLarge, FullWidth = true, BackdropClick = false };

        await DialogService.ShowAsync<CharacterAddPotentialModal>("Add a potential", parameters, options);

    }

    private async Task UpdateXp()
    {
        if (Character is null)
            return;

        var response = await Client!.PutAsJsonAsync($"/characters/xp/?roomId={Character.IdRoom}", new IdIntEditDto {Id = Character.Id, Value = Character.Experience });

        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
        }
    }

    private async Task UpdateChroniclerMoney()
    {
        if (Character is null)
            return;

        var response = await Client!.PutAsJsonAsync($"/characters/chroniclermoney/?roomId={Character.IdRoom}", new IdIntEditDto { Id = Character.Id, Value = Character.ChroniclerMoney });

        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
        }
    }

    private async Task UpdateDinar()
    {
        if (Character is null)
            return;

        var response = await Client!.PutAsJsonAsync($"/characters/dinar/?roomId={Character.IdRoom}", new IdIntEditDto { Id = Character.Id, Value = Character.DinarMoney });

        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
        }
    }

    private async Task UpdatePermanentSporeInfestation()
    {
        if (Character is null)
            return;

        var response = await Client!.PutAsJsonAsync($"/characters/permanent-spore-infestation/?roomId={Character.IdRoom}", new IdIntEditDto { Id = Character.Id, Value = Character.PermanentSporeInfestation });

        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
        }
    }
    
    private async Task UpdateEgo(int newValue)
    {
        if (Character is null)
            return;

        Character.Ego = newValue;

        var response = await Client!.PutAsJsonAsync($"/characters/ego/?roomId={Character.IdRoom}", new IdIntEditDto { Id = Character.Id, Value = Character.Ego });

        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
        }
    }

    private async Task UpdateCurrentSporeInfestation(int newValue)
    {
        if (Character is null)
            return;

        Character.CurrentSporeInfestation = newValue;

        var response = await Client!.PutAsJsonAsync($"/characters/current-spore-infestation/?roomId={Character.IdRoom}", new IdIntEditDto { Id = Character.Id, Value = Character.CurrentSporeInfestation });

        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
        }
    }

    private async Task UpdateFleshWounds(int newValue)
    {
        if (Character is null)
            return;

        Character.FleshWounds = newValue;

        var response = await Client!.PutAsJsonAsync($"/characters/fleshwounds/?roomId={Character.IdRoom}", new IdIntEditDto { Id = Character.Id, Value = Character.FleshWounds });

        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
        }
    }

    private async Task UpdateTrauma(int newValue)
    {
        if (Character is null)
            return;

        Character.Trauma = newValue;

        var response = await Client!.PutAsJsonAsync($"/characters/trauma/?roomId={Character.IdRoom}", new IdIntEditDto { Id = Character.Id, Value = Character.Trauma });

        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
        }
    }

    private async Task UpdateBackgroundLevel(CharacterBackgroundDisplayDto background, int newValue)
    {
        if (Character is null)
            return;

        background.Level = newValue;

        var updateDto = new CharacterBackgroundDto
        {
            CharacterId = Character.Id,
            BackgroundId = background.BackgroundId,
            Level = newValue
        };

        var response = await Client!.PutAsJsonAsync($"/character-backgrounds/?roomId={Character.IdRoom}", updateDto);
        if (!response.IsSuccessStatusCode) {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
            return;
        }
    }

    private async Task ChangeAttributeLevel(CharacterAttributeDisplayDto attribute, int direction)
    {
        if (Character is null) return;

        int oldValue = attribute.Level;
        int newValue = oldValue + direction;
        int cost = CalculateXpCostForAttribute(Character, attribute, oldValue, newValue);

        if (direction > 0)
        {
            if (Character.Experience < cost)
            {
                Snackbar.Add($"Not enough XP! Needed: {cost}, Available: {Character.Experience}", Severity.Error);
                return;
            }
            Snackbar.Add($"{attribute.Name} increased to {newValue} (Cost {cost} XP)", Severity.Success);
        }
        else
        {
            Snackbar.Add($"{attribute.Name} decreased to {newValue}. Refunded {cost} XP.", Severity.Info);
        }

        attribute.Level = newValue;

        await UpdateCharacterAttribute(attribute);
    }

    private async Task ChangeSkillLevel(CharacterSkillDisplayDto skill, int direction)
    {
        if (Character is null)
            return;

        int oldValue = skill.Level;
        int newValue = oldValue + direction;
        int cost = CalculateXpCostForSkill(Character, skill, oldValue, newValue);

        if (direction > 0)
        {
            if (Character.Experience < cost)
            {
                Snackbar.Add($"Not enough XP! Needed: {cost}, Available: {Character.Experience}", Severity.Error);
                return;
            }
            Snackbar.Add($"{skill.Name} increased to {newValue} (Cost {cost} XP)", Severity.Success);
        }
        else
        {
            Snackbar.Add($"{skill.Name} decreased to {newValue}. Refunded {cost} XP.", Severity.Info);
        }

        skill.Level = newValue;

        await UpdateCharacterSkill(skill);

        if (newValue > 0)
        {
            var opposingSkillName = GetOpposingSkillName(skill.Name);
            var opposingSkill = opposingSkillName is null
                ? null
                : Character.Skills.First(s => s.Name == opposingSkillName);

            if (opposingSkill is not null && opposingSkill.Level > 0)
            {
                opposingSkill.Level = 0;
                await UpdateCharacterSkill(opposingSkill);
            }
        }
    }

    private async Task UpdateCharacterAttribute(CharacterAttributeDisplayDto attribute)
    {
        var updateDto = new CharacterAttributeDto
        {
            CharacterId = Character!.Id,
            AttributeId = attribute.AttributeId,
            Level = attribute.Level
        };

        var response = await Client!.PutAsJsonAsync($"/character-attributes/?roomId={Character.IdRoom}", updateDto);
        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
            return;
        }
    }

    private async Task UpdateCharacterSkill(CharacterSkillDisplayDto skill)
    {
        var updateDto = new CharacterSkillDto
        {
            CharacterId = Character!.Id,
            SkillId = skill.SkillId,
            Level = skill.Level
        };

        var response = await Client!.PutAsJsonAsync($"/character-skills/?roomId={Character.IdRoom}", updateDto);

        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
        }
    }

    private async Task UpdateCharacterPotential(CharacterPotentialDisplayDto potential)
    {
        var updateDto = new CharacterPotentialDto
        {
            CharacterId = Character!.Id,
            PotentialId = potential.PotentialId,
            Level = potential.Level
        };
        var response = await Client!.PutAsJsonAsync($"/character-potentials/?roomId={Character!.IdRoom}", updateDto);
        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
        }
    }

    private async Task UpdateCharacterNotes()
    {
        if (Character is null)
            return;

        var response = await Client!.PutAsJsonAsync($"/characters/notes/?roomId={Character.IdRoom}", new IdStringEditDto { Id = Character.Id, Value = Character.Notes });

        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
        }
    }

    private async Task ChangePotentialLevel(CharacterPotentialDisplayDto potential, int direction)
    {
        if (Character is null)
            return;

        int oldValue = potential.Level;
        int newValue = oldValue + direction;
        int cost = CalculateXpCostForPotential(Character, oldValue, newValue);

        if (direction > 0)
        {
            if (Character.Experience < cost)
            {
                Snackbar.Add($"Not enough XP! Needed: {cost}, Available: {Character.Experience}", Severity.Error);
                return;
            }
            Snackbar.Add($"{potential.Name} increased to {newValue} (Cost {cost} XP)", Severity.Success);
        }
        else
        {
            Snackbar.Add($"{potential.Name} decreased to {newValue}. Refunded {cost} XP.", Severity.Info);
        }

        potential.Level = newValue;

        await UpdateCharacterPotential(potential);
    }

    private static int CalculateXpCostForAttribute(CharacterDisplayDto character, CharacterAttributeDisplayDto attribute, int oldValue, int newValue)
    {
        bool isPreferred =
            character.IsFocusOriented && new[] { "INTELLECT", "AGILITY", "PSYCHE" }.Contains(attribute.Name.ToUpper()) ||
            !character.IsFocusOriented && new[] { "BODY", "CHARISMA", "INSTINCT" }.Contains(attribute.Name.ToUpper());

        int factor = isPreferred ? 10 : 12;
        int level = newValue > oldValue ? newValue : oldValue;
        return level * factor;
    }

    private static int CalculateXpCostForSkill(CharacterDisplayDto character, CharacterSkillDisplayDto skill, int oldValue, int newValue)
    {
        var attribute = character.Attributes.FirstOrDefault(a => a.AttributeId == skill.AttributeId);
        bool isPreferred = attribute is not null &&
            (character.IsFocusOriented && new[] { "INTELLECT", "AGILITY", "PSYCHE" }.Contains(attribute.Name.ToUpper()) ||
             !character.IsFocusOriented && new[] { "BODY", "CHARISMA", "INSTINCT" }.Contains(attribute.Name.ToUpper()));

        int factor = isPreferred ? 4 : 5;
        int level = newValue > oldValue ? newValue : oldValue;
        return level * factor;
    }

    private static int CalculateXpCostForPotential(CharacterDisplayDto character, int oldValue, int newValue)
    {
        int totalPotentialLevels = character.Potentials.Sum(p => p.Level);
        int cost = newValue > oldValue ? totalPotentialLevels+1 : totalPotentialLevels ;
        return cost * 10;
    }

    private async Task ConfirmDeleteCharacterPotential(Guid characterPotentialId)
    {
        var parameters = new DialogParameters<ConfirmationDialog>
        {
            { "ContentText", "Delete character potential?" }
        };

        var options = new DialogOptions() { CloseButton = true, MaxWidth = MaxWidth.Small };

        var dialog = await DialogService.ShowAsync<ConfirmationDialog>("Confirm", parameters, options);
        var result = await dialog.Result;

        if (result is not null && !result.Canceled)
        {
            await DeleteCharacterPotential(characterPotentialId);
        }
    }

    private async Task DeleteCharacterPotential(Guid characterPotentialId)
    {
        if (Character is null)
            return;

        var response = await Client!.DeleteAsync($"/character-potentials/{Character.Id}/{characterPotentialId}?roomId={Character.IdRoom}");
        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
        }
    }

    private string GetCharacterUrl(Guid characterId, string view)
    => $"/popped-out/{characterId}/{view}?roomId={Character?.IdRoom}";

}
