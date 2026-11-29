using Models.Models.ProlongedInteraction;
using Models.Models.WorldEntities;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions;

public class ArrestLootProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model;

	private readonly WorldEntitiesModel _worldEntitiesModel;

	public LocalizedString Label { get; }

	public bool IsActive => false;

	public long EndTs => 0L;

	public long Duration => 0L;

	public ArrestLootProlongedAction(ProlongedInteractionModel model, LocalizedString label, WorldEntitiesModel worldEntitiesModel)
	{
	}

	private long GetDuration()
	{
		return 0L;
	}

	public void Interrupt(BattleInputModel battleInputModel)
	{
	}
}
