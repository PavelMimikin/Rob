using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Plot.LocationPlot.Unlock;

public class PlotUnlockBuilderTargetActions
{
	private readonly GlobalModel _globalModel;

	private readonly BattleModel _battleModel;

	private readonly int _spotIndex;

	private bool _isSendingMessage;

	public TargetAction Interact { get; }

	public PlotUnlockBuilderTargetActions(GlobalModel globalModel, BattleModel battleModel, int spotIndex, LocalizedString actionHint, TargetPriorityViewDescription targetActionPriority)
	{
	}

	private void InteractAction()
	{
	}

	private void UnavailableAction(LocalizedString localizedString, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}
}
