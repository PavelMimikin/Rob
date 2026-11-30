using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.Player.Weapon;
using Game.Battle.Inventory;
using Game.Shared.Models;
using Models.Models.EquipAmmoModel;
using Models.Models.EquipSlotsModel;
using Models.Models.Health;
using Models.Models.PocketsModel;
using Models.Models.QuickSlotSelectProgress;
using Models.Models.SelectedQuickSlot;
using Models.References.Inventory;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerAimNotificationUpdater : IUpdater
	{
		private enum AimNotification
		{
			None = 0,
			NoAmmo = 1,
			WeaponIsBroken = 2,
			VestIsBroken = 3
		}

		private readonly SelectedQuickSlotModel _selectedQuickSlot;

		private readonly IEquipAmmoModel _equipAmmo;

		private readonly IEquipSlotsModel _equipSlots;

		private readonly QuickSlotSelectProgressModel _quickSlotSelectProgress;

		private readonly GroupsInventoryItemsModel _groupsInventoryItemsModel;

		private readonly SelectedItemModel _selectedItemModel;

		private readonly HealthModel _health;

		private readonly IPocketsModel _pocketsModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly NotificationKeys _notificationKeys;

		private AimNotification _aimNotification;

		private QuickSlotDescription _selectedSlot;

		public PlayerAimNotificationUpdater(SelectedQuickSlotModel selectedQuickSlot, IEquipAmmoModel equipAmmo, IEquipSlotsModel equipSlots, QuickSlotSelectProgressModel quickSlotSelectProgress, GroupsInventoryItemsModel groupsInventoryItemsModel, SelectedItemModel selectedItemModel, HealthModel health, IPocketsModel pocketsModel, PersonalNotificationModel personalNotificationModel, NotificationKeys notificationKeys)
		{
		}

		public void Update()
		{
		}

		private AimNotification GetAimNotification()
		{
			return AimNotification.None;
		}
	}
}
