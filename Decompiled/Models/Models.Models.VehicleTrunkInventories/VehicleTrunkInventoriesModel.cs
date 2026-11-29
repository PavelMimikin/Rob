using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.CargoInventory;
using Models.Models.InventoryModel;

namespace Models.Models.VehicleTrunkInventories;

public record VehicleTrunkInventoriesModel(int Id, IInventoryModel Inventory, CargoInventoryModel CargoInventoryModel)
{
	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public int Id { get; set; }

	public IInventoryModel Inventory { get; set; }

	public CargoInventoryModel CargoInventoryModel { get; set; }

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(VehicleTrunkInventoriesModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected VehicleTrunkInventoriesModel(VehicleTrunkInventoriesModel original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int Id, out IInventoryModel Inventory, out CargoInventoryModel CargoInventoryModel)
	{
		Id = default;
		Inventory = null;
		CargoInventoryModel = null;
	}
}
