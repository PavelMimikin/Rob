using Framework.Core.Now;
using Models.Models.PrimitiveModel;
using Models.Models.ProlongedInteraction;
using Models.Models.WorldEntities;
using Models.Prediction.BattleInput;
using Models.References;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions;

public class TakeCargoProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model;

	private readonly WorldEntitiesModel _worldEntitiesModel;

	private readonly INow _now;

	private readonly IPrimitiveModel<LocationEventDescription> _eventModel;

	public LocalizedString Label { get; }

	public bool IsActive => false;

	public long EndTs => 0L;

	public long Duration => 0L;

	public TakeCargoProlongedAction(ProlongedInteractionModel model, WorldEntitiesModel worldEntitiesModel, INow now, LocalizedString label, IPrimitiveModel<LocationEventDescription> eventModel)
	{
	}

	public void Interrupt(BattleInputModel battleInputModel)
	{
	}

	private long GetTakeTime(int entityId)
	{
		return 0L;
	}
}
