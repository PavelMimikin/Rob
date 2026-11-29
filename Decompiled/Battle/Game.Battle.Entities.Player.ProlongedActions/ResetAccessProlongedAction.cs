using Game.Battle.EntityModel.AccessEntity;
using Models.Models.ProlongedInteraction;
using Models.Models.WorldEntities;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions;

public class ResetAccessProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model;

	private readonly WorldEntitiesModel _worldEntitiesModel;

	private readonly AccessEntityViewDescriptions _accessEntityViewDescriptions;

	public LocalizedString Label => null;

	public bool IsActive => false;

	public long EndTs => 0L;

	public long Duration => 0L;

	public ResetAccessProlongedAction(ProlongedInteractionModel model, WorldEntitiesModel worldEntitiesModel, AccessEntityViewDescriptions accessEntityViewDescriptions)
	{
	}

	public void Interrupt(BattleInputModel battleInputModel)
	{
	}
}
