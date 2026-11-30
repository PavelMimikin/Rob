using Models.References.Inventory;

namespace Models.Inventory.ItemActionModel
{
	public interface IItemActionModel
	{
		bool IsSlotBusy { get; }

		bool CheckSet(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, out bool isSet);

		bool CheckMoveFrom(int count, out InventoryItemDescription item, out int ammo, out int durability, out int cumulativePoints, out bool isUnset);

		bool CheckMoveTo(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, IItemActionModel fromModel, out bool isSet);

		bool CheckUnset();

		bool CheckSwap(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints);

		bool TryGetContent(out InventoryItemDescription item, out int count, out int ammo, out int durability, out int cumulativePoints);

		bool AreEqual(IItemActionModel other);

		void Set(long now, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints);

		void Unset();

		void ChangeStack(int count);

		void ChangeAmmo(int ammo);

		bool CheckUnloadAmmo(long now);
	}
}
