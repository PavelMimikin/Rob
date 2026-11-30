using System.Runtime.CompilerServices;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using Models.References.BreakableCollider;
using UnityEngine.Localization;

namespace Game.Battle.BreakableCollider
{
	public class BreakableColliderTargetActions
	{
		private readonly int _breakableColliderId;

		private readonly BattleInputModel _battleInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _soundModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private bool _isAlarmEnabled;

		[CompilerGenerated]
		private readonly TargetAction _003CBreak_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnavailableTargetAction _003CBreakUnavailableRole_003Ek__BackingField;

		public TargetAction Break
		{
			[CompilerGenerated]
			get
			{
				return _003CBreak_003Ek__BackingField;
			}
		}

		public UnavailableTargetAction BreakUnavailableRole
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakUnavailableRole_003Ek__BackingField;
			}
		}

		public BreakableColliderTargetActions(LocationBreakableColliderDescription breakableColliderDescription, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalModel globalModel)
		{
		}

		private void SendBreakInput()
		{
		}

		private void UnavailableRole()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
