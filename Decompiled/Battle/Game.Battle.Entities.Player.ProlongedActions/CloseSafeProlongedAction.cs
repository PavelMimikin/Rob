using Models.Models.ProlongedInteraction;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions;

public class CloseSafeProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model;

	public bool IsActive => false;

	public long EndTs => 0L;

	public long Duration => 0L;

	public LocalizedString Label { get; }

	public CloseSafeProlongedAction(ProlongedInteractionModel model, LocalizedString label)
	{
	}

	public void Interrupt(BattleInputModel battleInputModel)
	{
	}
}
