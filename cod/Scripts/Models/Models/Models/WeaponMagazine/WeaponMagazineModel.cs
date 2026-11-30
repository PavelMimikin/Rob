using Models.Models.AmmoModel;
using Models.Models.EquipAmmoModel;
using Models.Models.SelectedQuickSlot;
using Models.Models.WeaponModel;

namespace Models.Models.WeaponMagazine
{
	public class WeaponMagazineModel
	{
		private readonly IWeaponModel _weaponModel;

		private readonly IEquipAmmoModel _equipAmmo;

		private readonly SelectedQuickSlotModel _selectedQuickSlot;

		public int Amount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		private IAmmoModel Ammo
		{
			get
			{
				return null;
			}
		}

		public WeaponMagazineModel(IWeaponModel weaponModel, IEquipAmmoModel equipAmmo, SelectedQuickSlotModel selectedQuickSlot)
		{
		}

		public bool IsEmpty()
		{
			return false;
		}

		public bool IsFull()
		{
			return false;
		}
	}
}
