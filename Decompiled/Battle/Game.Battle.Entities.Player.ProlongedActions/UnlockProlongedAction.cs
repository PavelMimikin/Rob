using Game.Battle.Entities.DeferredOpen;
using Models.Models.ProlongedInteraction;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions;

public class UnlockProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model;

	private readonly DeferredOpenModel _deferredOpenModel;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly LocalizedString _searchLabel;

	private readonly LocalizedString _unlockLabel;

	private int _entityId;

	public LocalizedString Label => null;

	public bool IsActive => false;

	public long EndTs => 0L;

	public long Duration => 0L;

	public bool UsePredictExtraTime => false;

	public UnlockProlongedAction(ProlongedInteractionModel model, DeferredOpenModel deferredOpenModel, IBattleEntitiesModel battleEntitiesModel, LocalizedString searchLabel, LocalizedString unlockLabel)
	{
	}

	public void Interrupt(BattleInputModel battleInputModel)
	{
	}

	public void UpdateInterruptData()
	{
	}

	private long GetUnlockDuration(int entityId)
	{
		return 0L;
	}
}
