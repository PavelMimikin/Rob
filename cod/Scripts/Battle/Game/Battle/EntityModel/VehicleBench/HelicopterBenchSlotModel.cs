using System.Runtime.CompilerServices;
using Game.Battle.Entities.Plot.VehicleBench;
using Game.Battle.Inventory;
using Models.Models.InventoryItemModel;
using Models.Models.PlotHelicopter;
using Models.Models.PlotVehicleModel;
using Models.References.Inventory;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class HelicopterBenchSlotModel : IVehicleBenchSlotModel, IItemSlotModel
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotHelicopterModel _003CPlotHelicopterModel_003Ek__BackingField;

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

		public PlotHelicopterModel PlotHelicopterModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotHelicopterModel_003Ek__BackingField;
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

		public HelicopterBenchSlotModel(int entityId, PlotHelicopterModel plotHelicopterModel)
		{
		}

		public IItemMoveContext CreateMoveContext()
		{
			return null;
		}
	}
}
