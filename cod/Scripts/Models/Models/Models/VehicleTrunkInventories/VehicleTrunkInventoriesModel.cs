using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.CargoInventory;
using Models.Models.InventoryModel;

namespace Models.Models.VehicleTrunkInventories
{
	public class VehicleTrunkInventoriesModel : IEquatable<VehicleTrunkInventoriesModel>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public int Id { get; set; }

		public IInventoryModel Inventory { get; set; }

		public CargoInventoryModel CargoInventoryModel { get; set; }

		public VehicleTrunkInventoriesModel(int Id, IInventoryModel Inventory, CargoInventoryModel CargoInventoryModel)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(VehicleTrunkInventoriesModel left, VehicleTrunkInventoriesModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(VehicleTrunkInventoriesModel left, VehicleTrunkInventoriesModel right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(VehicleTrunkInventoriesModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected VehicleTrunkInventoriesModel([System.Runtime.CompilerServices.Nullable(1)] VehicleTrunkInventoriesModel original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int Id, out IInventoryModel Inventory, out CargoInventoryModel CargoInventoryModel)
		{
			Id = default(int);
			Inventory = null;
			CargoInventoryModel = null;
		}
	}
}
