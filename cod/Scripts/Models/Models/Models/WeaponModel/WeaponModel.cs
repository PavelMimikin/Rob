using Models.Models.InventoryItemModel;
using Models.References.Weapon;

namespace Models.Models.WeaponModel
{
	public class WeaponModel : IWeaponModel
	{
		private readonly IInventoryItemModel _itemInHands;

		public bool HasValue
		{
			get
			{
				return false;
			}
		}

		public WeaponDescription Value
		{
			get
			{
				return null;
			}
		}

		public WeaponModel(IInventoryItemModel itemInHands)
		{
		}
	}
}
