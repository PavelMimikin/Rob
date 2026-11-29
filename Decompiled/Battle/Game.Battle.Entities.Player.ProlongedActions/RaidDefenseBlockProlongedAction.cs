using Models.Models.InventoryModel;
using Models.Models.ProlongedInteraction;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions;

public class RaidDefenseBlockProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model;

	private readonly IInventoryModel _inventory;

	public LocalizedString Label { get; }

	public bool IsActive => false;

	public long EndTs => 0L;

	public long Duration => 0L;

	public RaidDefenseBlockProlongedAction(ProlongedInteractionModel model, IInventoryModel inventory, LocalizedString label)
	{
	}

	public void Interrupt(BattleInputModel battleInputModel)
	{
	}
}
