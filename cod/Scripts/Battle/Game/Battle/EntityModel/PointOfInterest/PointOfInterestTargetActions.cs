using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.PointOfInterest
{
	public class PointOfInterestTargetActions
	{
		private readonly int _entityId;

		private readonly BattleInputModel _battleInputModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		[CompilerGenerated]
		private readonly TargetAction _003CUsePointOfInterest_003Ek__BackingField;

		public TargetAction UsePointOfInterest
		{
			[CompilerGenerated]
			get
			{
				return _003CUsePointOfInterest_003Ek__BackingField;
			}
		}

		public PointOfInterestTargetActions(int entityId, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, LocalizedString defaultUseText, LocalizedString uniqueUseText, TargetPriorityViewDescription priority)
		{
		}

		private void StartUse()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
