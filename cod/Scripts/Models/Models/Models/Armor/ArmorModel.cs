using Models.Models.AmmoModel;
using Models.Models.EquipSlotModel;
using Models.Models.EquipSlotsDelays;
using Models.References.Inventory;

namespace Models.Models.Armor
{
	public class ArmorModel
	{
		private readonly EquipSlotDescription _equipSlot;

		private readonly IEquipSlotModel _bodyArmorSlotModel;

		private readonly IAmmoModel _amountModel;

		private readonly EquipSlotsDelaysModel _equipSlotsDelays;

		public int Amount
		{
			get
			{
				return 0;
			}
		}

		public ArmorDescription Armor
		{
			get
			{
				return null;
			}
		}

		public ArmorModel(IEquipSlotModel bodyArmorSlotModel, IAmmoModel ammo, EquipSlotsDelaysModel equipSlotsDelays)
		{
		}

		public void Damage(int damage)
		{
		}

		public void Restore(int segmentsCount)
		{
		}

		public bool HasArmorItem(long now)
		{
			return false;
		}

		public bool HasArmor(long now)
		{
			return false;
		}

		public bool IsBroken(long now)
		{
			return false;
		}

		private bool IsEquipSlotDelayActive(long now)
		{
			return false;
		}
	}
}
