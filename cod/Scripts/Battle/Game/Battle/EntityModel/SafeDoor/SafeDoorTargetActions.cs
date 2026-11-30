using System.Runtime.CompilerServices;
using Game.Battle.BecomeRobber;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.SafeDoor;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.SafeDoor
{
	public class SafeDoorTargetActions
	{
		private readonly SafeDoorModel _safeDoorModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		[CompilerGenerated]
		private readonly TargetAction _003CSetDrill_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CRemoveDrill_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnavailableTargetAction _003CHasNoDrill_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnavailableTargetAction _003CHasCargo_003Ek__BackingField;

		public TargetAction SetDrill
		{
			[CompilerGenerated]
			get
			{
				return _003CSetDrill_003Ek__BackingField;
			}
		}

		public TargetAction RemoveDrill
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoveDrill_003Ek__BackingField;
			}
		}

		public UnavailableTargetAction HasNoDrill
		{
			[CompilerGenerated]
			get
			{
				return _003CHasNoDrill_003Ek__BackingField;
			}
		}

		public UnavailableTargetAction HasCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CHasCargo_003Ek__BackingField;
			}
		}

		public SafeDoorTargetActions(SafeDoorModel safeDoorModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleScreenContent battleScreenContent, BattleInputModel battleInputModel, BecomeRobberNotificationModel becomeRobberNotificationModel, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		private void SetDrillAvailable()
		{
		}

		private void RemoveDrillAvailable()
		{
		}

		private void UnavailableWithRobberNotification(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
