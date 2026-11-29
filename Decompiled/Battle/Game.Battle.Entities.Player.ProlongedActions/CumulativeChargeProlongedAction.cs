using Models.Models.ProlongedInteraction;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions;

internal class CumulativeChargeProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model;

	private int _entityId;

	public bool IsActive => false;

	public long EndTs => 0L;

	public long Duration => 0L;

	public LocalizedString Label { get; }

	public CumulativeChargeProlongedAction(ProlongedInteractionModel model, LocalizedString label)
	{
	}

	public void Interrupt(BattleInputModel battleInputModel)
	{
	}

	public void UpdateInterruptData()
	{
	}
}
