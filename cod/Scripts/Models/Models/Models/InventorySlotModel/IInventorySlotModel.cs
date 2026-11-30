using Models.Models.AmmoModel;
using Models.Models.CumulativePointsModel;
using Models.Models.DurabilityModel;
using Models.Models.InventoryItemModel;
using Models.Models.InventoryStackModel;
using Models.References.Inventory;

namespace Models.Models.InventorySlotModel
{
	public interface IInventorySlotModel
	{
		InventorySlotDescription Description { get; }

		IInventoryItemModel ItemModel { get; }

		IInventoryStackModel StackModel { get; }

		IAmmoModel AmmoModel { get; }

		IDurabilityModel DurabilityModel { get; }

		ICumulativePointsModel CumulativePointsModel { get; }

		void Set(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints);

		void Unset();
	}
}
