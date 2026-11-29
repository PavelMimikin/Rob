using System.Numerics;
using Framework.Core.Collections;
using Models.Models.AccessEntity;
using Models.Models.BattleCharacter;
using Models.Models.LootObjectModel.Static;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;
using Models.References.Location;

namespace Models.Models.ProlongedInteractionHandler.Handlers;

public class ResetAccessModel : CommonProlongedInteractionHandlerModel
{
	private readonly ReadOnly.Dictionary<int, AccessEntityModel> _accessEntities;

	private readonly ReadOnly.Dictionary<int, StaticLootObjectModel> _staticLootObjects;

	private readonly ComputedLocationDescription _location;

	private readonly IWorldInterruptModel _worldInterruptModel;

	public override MutuallyExclusiveProcessesDescription Process => null;

	internal override UseEntityCommandDescription StartCommand => null;

	internal override UseEntityCommandDescription StopCommand => null;

	public ResetAccessModel(ReadOnly.Dictionary<int, AccessEntityModel> accessEntities, ReadOnly.Dictionary<int, StaticLootObjectModel> staticLootObjects, ComputedLocationDescription location, IWorldInterruptModel worldInterruptModel)
	{
	}

	public override bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole)
	{
		return false;
	}

	public override void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel)
	{
	}

	public override bool TryFinishPrediction(long now, BattleCharacterModel characterModel)
	{
		return false;
	}

	public override bool TryGetTargetPosition(int entityId, out Vector3 position)
	{
		position = default;
		return false;
	}
}
