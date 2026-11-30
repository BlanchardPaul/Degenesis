using Degenesis.Shared.DTOs.Characters.Display;
using Microsoft.AspNetCore.Components;

namespace Degenesis.UI.Blazor.Components.Pages.Rooms.Character;
public partial class RoomGmCharacterList
{
    [Parameter]
    public List<CharacterDisplayForGMListDto> GmCharacters { get; set; } = [];
    [Parameter] public Guid IdRoom { get; set; }

    private string GetCharacterUrl(Guid characterId, string view)
        => $"/popped-out/{characterId}/{view}?roomId={IdRoom}";
}