using Models.Models.ProlongedInteraction;
using Models.Prediction.BattleInput;
using Models.References.HideObject;
using Models.References.Location;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions;

public class HideInObjectProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model;

	private readonly LocationDescription _location;

	private int _entityId;

	public LocalizedString Label { get; }

	public bool IsActive => false;

	public long EndTs => 0L;

	public bool UsePredictExtraTime => false;

	public long Duration => 0L;

	private LocationHideObjectDescription LocationHideObjectDescription => null;

	public HideInObjectProlongedAction(ProlongedInteractionModel model, LocationDescription location, LocalizedString label)
	{
	}

	public void Interrupt(BattleInputModel battleInputModel)
	{
	}

	public void UpdateInterruptData()
	{
	}
}
