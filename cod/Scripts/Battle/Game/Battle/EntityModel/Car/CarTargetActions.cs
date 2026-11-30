using System.Runtime.CompilerServices;
using AK.Wwise;
using Game.Battle.Car;
using Game.Battle.Inventory;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Prediction.BattleInput;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Car
{
	public class CarTargetActions
	{
		private const float SoundCooldown = 0.5f;

		private readonly BattleInputModel _battleInputModel;

		private readonly CarEntityModel _carEntityModel;

		private readonly InventoryDialogModel _inventoryDialogModel;

		private readonly GameObject _carSoundEmitter;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly Event _attemptToOpenClosedDoor;

		private float _cooldownTs;

		[CompilerGenerated]
		private readonly TargetAction _003CEnter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITargetAction _003CEnterPoliceCarUnavailable_003Ek__BackingField;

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

		public ITargetAction EnterPoliceCarUnavailable
		{
			[CompilerGenerated]
			get
			{
				return _003CEnterPoliceCarUnavailable_003Ek__BackingField;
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

		public CarTargetActions(BattleInputModel battleInputModel, CarEntityModel carEntityModel, CarViewDescriptions carViewDescriptions, TargetPriorityViewDescription targetPriorityViewDescription, InventoryDialogModel inventoryDialogModel, GameObject carSoundEmitter, LocalizationKeys localizationKeys, PersonalNotificationModel personalNotificationModel)
		{
		}

		private void EnterCar()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
