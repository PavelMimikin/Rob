using Models.Models.ProlongedInteraction;
using Models.Models.WorldEntities;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions;

public class TakeCashProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly WorldEntitiesModel _worldEntitiesModel;

	public LocalizedString Label { get; }

	public bool IsActive => false;

	public long EndTs => 0L;

	public long Duration => 0L;

	public TakeCashProlongedAction(ProlongedInteractionModel model, LocalizedString label, IBattleEntitiesModel battleEntitiesModel)
	{
	}

	public void Interrupt(BattleInputModel battleInputModel)
	{
	}

	private long GetDuration(int entityId)
	{
		return 0L;
	}
}
