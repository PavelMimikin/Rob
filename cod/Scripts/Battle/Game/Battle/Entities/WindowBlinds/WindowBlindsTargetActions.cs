using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.WindowBlinds
{
	public class WindowBlindsTargetActions
	{
		private readonly BattleInputModel _battleInputModel;

		private readonly WindowBlindsEntityModel _entityModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		[CompilerGenerated]
		private readonly TargetAction _003COpen_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CClose_003Ek__BackingField;

		public TargetAction Open
		{
			[CompilerGenerated]
			get
			{
				return _003COpen_003Ek__BackingField;
			}
		}

		public TargetAction Close
		{
			[CompilerGenerated]
			get
			{
				return _003CClose_003Ek__BackingField;
			}
		}

		public WindowBlindsTargetActions(GlobalModel globalModel, BattleModel battleModel, WindowBlindsEntityModel entityModel, BattleScreenContent battleScreenContent)
		{
		}

		private void OpenBlinds()
		{
		}

		private void CloseBlinds()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
