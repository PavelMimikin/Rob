using System.Runtime.CompilerServices;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Prediction.BattleInput;
using Models.References.CumulativeObjects;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Building
{
	public class CumulativeChargerTargetActions
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly int _entityId;

		[CompilerGenerated]
		private readonly TargetAction _003CBeginCharging_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITargetAction _003CChargeUnavailableRole_003Ek__BackingField;

		public TargetAction BeginCharging
		{
			[CompilerGenerated]
			get
			{
				return _003CBeginCharging_003Ek__BackingField;
			}
		}

		public ITargetAction ChargeUnavailableRole
		{
			[CompilerGenerated]
			get
			{
				return _003CChargeUnavailableRole_003Ek__BackingField;
			}
		}

		public CumulativeChargerTargetActions(CumulativeChargerViewDescriptions viewDescriptions, UnavailableTargetActionsKeys unavailableKeys, PersonalNotificationModel personalNotificationModel, BattleModel battleModel, LocationCumulativeChargerDescription locationDescription, GlobalUISoundModel uiSoundModel, BattleScreenContent content)
		{
		}

		private void Charging()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		private void ChargeUnavailable()
		{
		}
	}
}
