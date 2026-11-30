using System.Runtime.CompilerServices;
using AK.Wwise;
using Game.Battle.Inventory;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.Helicopter;
using Models.Prediction.BattleInput;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Helicopter
{
	public class HelicopterTargetActions
	{
		private const float _soundCooldown = 0.5f;

		private readonly BattleInputModel _battleInputModel;

		private readonly int _entityId;

		private readonly InventoryDialogModel _inventoryDialogModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _attemptToOpenClosedDoor;

		private float _cooldownTs;

		[CompilerGenerated]
		private readonly TargetAction _003CEnter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITargetAction _003CEnterHelicopterUnavailable_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnavailableTargetAction _003CUnavailableInteraction_003Ek__BackingField;

		public TargetAction Enter
		{
			[CompilerGenerated]
			get
			{
				return _003CEnter_003Ek__BackingField;
			}
		}

		public ITargetAction EnterHelicopterUnavailable
		{
			[CompilerGenerated]
			get
			{
				return _003CEnterHelicopterUnavailable_003Ek__BackingField;
			}
		}

		public UnavailableTargetAction UnavailableInteraction
		{
			[CompilerGenerated]
			get
			{
				return _003CUnavailableInteraction_003Ek__BackingField;
			}
		}

		public HelicopterTargetActions(BattleInputModel battleInputModel, HelicopterModel helicopterModel, LocalizationKeys localizationKeys, InventoryDialogModel inventoryDialogModel, PersonalNotificationModel personalNotificationModel, TargetPriorityViewDescription targetPriorityViewDescription, HelicopterViewDescriptions helicopterViewDescriptions, GameObject soundEmitter)
		{
		}

		private void EnterHelicopter()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
