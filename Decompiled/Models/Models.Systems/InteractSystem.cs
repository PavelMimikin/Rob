using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.Interact;
using Models.Models.InteractRaycast;
using Models.Models.Request;
using Models.Models.WorldEntities;
using Models.References.Input;

namespace Models.Systems;

public class InteractSystem : System<(InteractModel interactModel, RequestModel<int> interactRequestModel, BattleCharacterModel battleCharacterModel, RequestModel<(UseEntityCommandDescription, int)> useEntityRequestModel)>
{
	private readonly WorldEntitiesModel _worldEntitiesModel;

	private readonly InteractRaycastModel _interactRaycastModel;

	public InteractSystem(WorldEntitiesModel worldEntitiesModel, InteractRaycastModel interactRaycastModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private void InteractRequestCheck(RequestModel<int> interactRequestModel, long now, InteractModel interactModel, BattleCharacterModel battleCharacterModel)
	{
	}

	private void UseEntityRequestCheck(RequestModel<(UseEntityCommandDescription, int)> useEntityRequestModel, long now, BattleCharacterModel battleCharacterModel)
	{
	}
}
