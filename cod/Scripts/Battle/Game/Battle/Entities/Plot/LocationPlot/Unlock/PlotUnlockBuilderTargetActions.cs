using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Plot.LocationPlot.Unlock
{
	public class PlotUnlockBuilderTargetActions
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly int _spotIndex;

		private bool _isSendingMessage;

		[CompilerGenerated]
		private readonly TargetAction _003CInteract_003Ek__BackingField;

		public TargetAction Interact
		{
			[CompilerGenerated]
			get
			{
				return _003CInteract_003Ek__BackingField;
			}
		}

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
}
