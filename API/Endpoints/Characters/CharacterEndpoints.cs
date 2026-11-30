using Business.Characters;
using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Characters.CRUD;
using System.Security.Claims;

namespace API.Endpoints.Characters;

public static class CharacterEndpoints
{
    public static void MapCharacterEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/characters").WithTags("Characters");

        group.MapGet("/{roomId:guid}", async (Guid roomId, ICharacterService service, ClaimsPrincipal user) =>
        {
            var result = await service.GetCharacterByUserAndRoomAsync(roomId, user?.Identity?.Name ?? string.Empty);
            return result.IsError ? Results.BadRequest(result) : Results.Ok(result);
        });

        group.MapGet("/gm/{roomId:guid}", async (Guid roomId, ICharacterService service, ClaimsPrincipal user) =>
        {
            var result = await service.GetAllCharactersInRoomAsync(roomId, user?.Identity?.Name ?? string.Empty);
            return result.IsError ? Results.BadRequest(result) : Results.Ok(result);
        });

        group.MapGet("/gm/character/{characterId:guid}", async (Guid characterId, ICharacterService service, ClaimsPrincipal user) =>
        {
            var result = await service.GetCharacterByIdForGMAsync(characterId, user?.Identity?.Name ?? string.Empty);
            return result.IsError ? Results.BadRequest(result) : Results.Ok(result);
        });

        group.MapPost("/", async (CharacterCreateDto character, ICharacterService service, ClaimsPrincipal user) =>
        {
            var result = await service.CreateCharacterAsync(character, user?.Identity?.Name ?? string.Empty);
            return result.IsError ? Results.BadRequest(result) : Results.Created();
        });

        group.MapPut("/basic-infos", async (CharacterBasicInfosEditDto characterBasicInfos, Guid roomId, ICharacterService service) =>
        {
            var result = await service.UpdateCharacterBasicInfosAsync(characterBasicInfos, roomId);
            return result.IsError ? Results.BadRequest(result) : Results.Ok();
        });
        
        group.MapPut("/chroniclermoney", async (IdIntEditDto characterChroniclerMoney, Guid roomId, ICharacterService service) =>
        {
            var result = await service.UpdateCharacterChroniclerMoneyAsync(characterChroniclerMoney, roomId);
            return result.IsError ? Results.BadRequest(result) : Results.Ok();
        });

        group.MapPut("/current-spore-infestation", async (IdIntEditDto characterCurrentSporeInfestation, Guid roomId, ICharacterService service) =>
        {
            var result = await service.UpdateCharacterCurrentSporeInfestationAsync(characterCurrentSporeInfestation, roomId);
            return result.IsError ? Results.BadRequest(result) : Results.Ok();
        });

        group.MapPut("/dinar", async (IdIntEditDto characterDinar, Guid roomId, ICharacterService service) =>
        {
            var result = await service.UpdateCharacterDinarAsync(characterDinar, roomId);
            return result.IsError ? Results.BadRequest(result) : Results.Ok();
        });

        group.MapPut("/ego", async (IdIntEditDto characterEgo, Guid roomId, ICharacterService service) =>
        {
            var result = await service.UpdateCharacterEgoAsync(characterEgo, roomId);
            return result.IsError ? Results.BadRequest(result) : Results.Ok();
        });

        group.MapPut("/fleshwounds", async (IdIntEditDto characterFleshWounds, Guid roomId, ICharacterService service) =>
        {
            var result = await service.UpdateCharacterFleshWoundsAsync(characterFleshWounds, roomId);
            return result.IsError ? Results.BadRequest(result) : Results.Ok();
        });

        group.MapPut("/notes", async (IdStringEditDto characterNotes, Guid roomId, ICharacterService service) =>
        {
            var result = await service.UpdateCharacterNotesAsync(characterNotes, roomId);
            return result.IsError ? Results.BadRequest(result) : Results.Ok();
        });
        group.MapPut("/inventory-notes", async (IdStringEditDto characterInventoryNotes, Guid roomId, ICharacterService service) =>
        {
            var result = await service.UpdateCharacterInventoryNotesAsync(characterInventoryNotes, roomId);
            return result.IsError ? Results.BadRequest(result) : Results.Ok();
        });


        group.MapPut("/permanent-spore-infestation", async (IdIntEditDto characterPermanentSporeInfestation, Guid roomId, ICharacterService service) =>
        {
            var result = await service.UpdateCharacterPermanentSporeInfestationAsync(characterPermanentSporeInfestation, roomId);
            return result.IsError ? Results.BadRequest(result) : Results.Ok();
        });

        group.MapPut("/rank", async (IdGuidEditDto characterRank, Guid roomId, ICharacterService service) =>
        {
            var result = await service.UpdateCharacterRankAsync(characterRank, roomId);
            return result.IsError ? Results.BadRequest(result) : Results.Ok();
        });

        group.MapPut("/trauma", async (IdIntEditDto characterTrauma, Guid roomId, ICharacterService service) =>
        {
            var result = await service.UpdateCharacterTraumaAsync(characterTrauma, roomId);
            return result.IsError ? Results.BadRequest(result) : Results.Ok();
        });

        group.MapPut("/xp", async (IdIntEditDto characterXp, Guid roomId, ICharacterService service) =>
        {
            var result = await service.UpdateCharacterXpAsync(characterXp, roomId);
            return result.IsError ? Results.BadRequest(result) : Results.Ok();
        });

        group.MapPost("/{characterId:guid}/avatar", async (Guid characterId, Guid roomId, IFormFile file, ICharacterService service, ClaimsPrincipal user) =>
        {
            var result = await service.SetCharacterAvatarAsync(characterId, roomId, file, user.Identity?.Name ?? string.Empty);
            return result.IsError ? Results.BadRequest(result) : Results.Ok();
        }).DisableAntiforgery();

        group.MapDelete("/{characterId:guid}/avatar", async (Guid characterId, Guid roomId, ICharacterService service, ClaimsPrincipal user) =>
        {
            var result = await service.RemoveCharacterAvatarAsync(characterId, roomId, user.Identity?.Name ?? string.Empty);
            return result.IsError ? Results.BadRequest(result) : Results.Ok();
        });

        group.MapDelete("/{roomId:guid}", async (Guid roomId, ICharacterService service, ClaimsPrincipal user) =>
        {
            var result = await service.DeleteCharacterAsync(roomId, user?.Identity?.Name ?? string.Empty);
            return result.IsError ? Results.BadRequest(result) : Results.NoContent();
        });
    }
}
