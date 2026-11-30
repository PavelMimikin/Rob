using System.Runtime.CompilerServices;
using Models.Data.Vehicle;
using Models.Models.CargoInventory;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;
using Models.Models.PrimitiveModel;

namespace Models.Models.PlotVehicleTrunk
{
	public class PlotVehicleTrunkModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CInventoryAdditionalLines_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryModel _003CInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryRevealIdModel _003CInventoryRevealIdModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CCargoInventoryAdditionalSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryModel _003CCargoInventoryModel_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> InventoryAdditionalLines
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryAdditionalLines_003Ek__BackingField;
			}
		}

		public IInventoryModel Inventory
		{
			[CompilerGenerated]
			get
			{
				return _003CInventory_003Ek__BackingField;
			}
		}

		public InventoryRevealIdModel InventoryRevealIdModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryRevealIdModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> CargoInventoryAdditionalSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoInventoryAdditionalSlots_003Ek__BackingField;
			}
		}

		public CargoInventoryModel CargoInventoryModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoInventoryModel_003Ek__BackingField;
			}
		}

		public PlotVehicleTrunkModel(int id, PlotVehicleTrunkEntityData data)
		{
		}
	}
}
