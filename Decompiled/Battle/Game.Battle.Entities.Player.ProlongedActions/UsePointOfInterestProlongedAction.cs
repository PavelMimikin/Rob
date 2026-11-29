using Models.Models.ProlongedInteraction;
using Models.Models.WorldEntities;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions;

public class UsePointOfInterestProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model;

	private readonly WorldEntitiesModel _worldEntitiesModel;

	public LocalizedString Label { get; }

	public bool IsActive => false;

	public long EndTs => 0L;

	public long Duration => 0L;

	public UsePointOfInterestProlongedAction(ProlongedInteractionModel model, LocalizedString label, WorldEntitiesModel worldEntitiesModel)
	{
	}

	public void Interrupt(BattleInputModel battleInputModel)
	{
	}

	private long GetUseTime(int entityId)
	{
		return 0L;
	}
}
