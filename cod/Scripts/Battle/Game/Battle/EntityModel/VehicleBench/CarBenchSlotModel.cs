using System.Runtime.CompilerServices;
using Game.Battle.Entities.Plot.VehicleBench;
using Game.Battle.Inventory;
using Models.Models.InventoryItemModel;
using Models.Models.PlotCarModel;
using Models.Models.PlotVehicleModel;
using Models.References.Inventory;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class CarBenchSlotModel : IVehicleBenchSlotModel, IItemSlotModel
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPlotCarModel _003CPlotCarModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryItemModel _003CInventoryItemModel_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public IPlotCarModel PlotCarModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotCarModel_003Ek__BackingField;
			}
		}

		public IPlotVehicleModel PlotVehicleModel
		{
			get
			{
				return null;
			}
		}

		public InventoryItemDescription InventoryItemDescription
		{
			get
			{
				return null;
			}
		}

		public IInventoryItemModel InventoryItemModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryItemModel_003Ek__BackingField;
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public CarBenchSlotModel(int entityId, IPlotCarModel plotCarModel)
		{
		}

		public IItemMoveContext CreateMoveContext()
		{
			return null;
		}
	}
}
