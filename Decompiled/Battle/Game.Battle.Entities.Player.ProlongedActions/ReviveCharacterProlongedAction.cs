using Models.Models.ProlongedInteraction;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions;

public class ReviveCharacterProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model;

	private int _entityId;

	public LocalizedString Label { get; }

	public bool IsActive => false;

	public long EndTs => 0L;

	public long Duration => 0L;

	public bool UsePredictExtraTime => false;

	public bool IsShowAim => false;

	public ReviveCharacterProlongedAction(ProlongedInteractionModel model, LocalizedString label)
	{
	}

	public void Interrupt(BattleInputModel battleInputModel)
	{
	}

	public void UpdateInterruptData()
	{
	}
}
