using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using UnityEngine.Localization;

namespace Game.Battle.Prison.Escape
{
	public class PrisonEscapeTargetActions
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		[CompilerGenerated]
		private readonly TargetAction _003COpen_003Ek__BackingField;

		public TargetAction Open
		{
			[CompilerGenerated]
			get
			{
				return _003COpen_003Ek__BackingField;
			}
		}

		public PrisonEscapeTargetActions(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent)
		{
		}

		private void OpenDialogAction()
		{
		}

		private void OpenRealmsList()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id)
		{
		}
	}
}
