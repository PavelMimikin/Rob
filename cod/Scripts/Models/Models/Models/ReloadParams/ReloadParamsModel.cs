using Framework.Replication.Data.Primitive;
using Models.Models.AmmoModel;
using Models.Models.EquipAmmoModel;
using Models.Models.EquipSlotsModel;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.Models.PrimitiveModel;
using Models.References.Inventory;
using Models.References.Weapon;

namespace Models.Models.ReloadParams
{
	public class ReloadParamsModel
	{
		private readonly IEquipSlotsModel _equipSlots;

		private readonly IEquipAmmoModel _equipAmmo;

		private readonly IInventoryModel _inventoryModel;

		private readonly IPrimitiveModel<bool> _isBackground;

		private readonly IPrimitiveData<InventorySlotDescription> _ammoInventorySlot;

		private readonly IPrimitiveData<InventorySlotDescription> _weaponInventorySlot;

		private readonly IPrimitiveData<EquipSlotDescription> _weaponEquipSlot;

		public InventorySlotDescription AmmoInventorySlot
		{
			get
			{
				return null;
			}
		}

		public InventorySlotDescription WeaponInventorySlot
		{
			get
			{
				return null;
			}
		}

		public EquipSlotDescription WeaponEquipSlot
		{
			get
			{
				return null;
			}
		}

		public bool IsBackground
		{
			get
			{
				return false;
			}
		}

		public bool IsAmmoSourceSpecified
		{
			get
			{
				return false;
			}
		}

		public ReloadParamsModel(IPrimitiveModel<bool> isBackground, IPrimitiveData<InventorySlotDescription> ammoInventorySlot, IPrimitiveData<InventorySlotDescription> weaponInventorySlot, IPrimitiveData<EquipSlotDescription> weaponEquipSlot, IEquipSlotsModel equipSlots, IEquipAmmoModel equipAmmo, IInventoryModel inventoryModel)
		{
		}

		public bool TryGetAmmoSlot(out IInventorySlotModel ammoSlotModel)
		{
			ammoSlotModel = null;
			return false;
		}

		public void SetParams(bool isBackground, InventorySlotDescription ammoInventorySlot, InventorySlotDescription weaponInventorySlot, EquipSlotDescription weaponEquipSlot)
		{
		}

		public void UnsetParams()
		{
		}

		public IInventoryModel GetAmmoInventory()
		{
			return null;
		}

		public WeaponDescription GetWeapon()
		{
			return null;
		}

		public IAmmoModel GetWeaponAmmo()
		{
			return null;
		}

		public bool HasAmmo()
		{
			return false;
		}
	}
}
