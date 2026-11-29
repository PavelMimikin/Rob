using Models.Inventory.ItemActionModel;
using Models.References.Inventory;

namespace Game.Battle.Entities.Plot.VehicleBench;

public class VehicleBenchItemActionModel : IItemActionModel
{
	private IVehicleBenchSlotModel _slotModel;

	private InventoryItemType _inventoryItemType;

	public bool IsSlotBusy => false;

	public void Initialize(IVehicleBenchSlotModel slotModel, InventoryItemType inventoryItemType)
	{
	}

	public bool CheckSet(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, out bool isSet)
	{
		isSet = default;
		return false;
	}

	public bool CheckMoveFrom(int count, out InventoryItemDescription item, out int ammo, out int durability, out int cumulativePoints, out bool isUnset)
	{
		item = null;
		ammo = default;
		durability = default;
		cumulativePoints = default;
		isUnset = default;
		return false;
	}

	public bool CheckMoveTo(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, IItemActionModel fromModel, out bool isSet)
	{
		isSet = default;
		return false;
	}

	public bool CheckUnset()
	{
		return false;
	}

	public bool CheckSwap(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints)
	{
		return false;
	}

	public bool TryGetContent(out InventoryItemDescription item, out int count, out int ammo, out int durability, out int cumulativePoints)
	{
		item = null;
		count = default;
		ammo = default;
		durability = default;
		cumulativePoints = default;
		return false;
	}

	public bool AreEqual(IItemActionModel other)
	{
		return false;
	}

	public void Set(long now, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints)
	{
	}

	public void Unset()
	{
	}

	public void ChangeStack(int count)
	{
	}

	public void ChangeAmmo(int ammo)
	{
	}

	public bool CheckUnloadAmmo(long now)
	{
		return false;
	}
}
