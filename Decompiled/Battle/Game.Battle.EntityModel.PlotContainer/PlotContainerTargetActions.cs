using Game.Battle.Entities.DeferredOpen;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Targets;
using Models.Models.PlotContainer;
using Models.Prediction.BattleInput;
using Models.References.PlotContainers;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.PlotContainer;

public class PlotContainerTargetActions
{
	private readonly PlotContainerModel _plotContainerModel;

	private readonly ObserverRequestModel _observerRequestModel;

	private readonly BattleModel _battleModel;

	private readonly GlobalModel _globalModel;

	private readonly BattleInputModel _battleInputModel;

	private readonly LocationPlotContainerDescription _locationPlotContainerDescription;

	private readonly DeferredOpenModel _deferredOpenModel;

	public (ITargetAction Action, TargetActionWithNotificationItem Open, TargetActionWithNotificationItem Repair) OpenAndRepair { get; }

	public TargetAction Open { get; }

	public TargetAction Breach { get; }

	public PlotContainerTargetActions(PlotContainerModel plotContainerModel, BattleScreenContent battleScreenContent, ObserverRequestModel observerRequestModel, BattleModel battleModel, GlobalModel globalModel)
	{
	}

	private void ExecuteOpen()
	{
	}

	private void Repair()
	{
	}

	private void BreachPlotContainer()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}
}
