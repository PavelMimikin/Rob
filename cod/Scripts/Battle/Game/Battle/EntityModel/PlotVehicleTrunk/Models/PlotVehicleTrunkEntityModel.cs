using System.Runtime.CompilerServices;
using Game.Battle.Inventory;
using Models.Models.PlotVehicleTrunk;
using Models.Models.VehicleTrunkInventories;

namespace Game.Battle.EntityModel.PlotVehicleTrunk.Models
{
	public class PlotVehicleTrunkEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly PlotVehicleTrunkModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BusySlotsModel _003CBusySlotsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChangedSlotsInventoryModel _003CChangedSlotsInventoryModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleTrunkInventoriesModel _003CInventoriesModel_003Ek__BackingField;

		public PlotVehicleTrunkModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public BusySlotsModel BusySlotsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBusySlotsModel_003Ek__BackingField;
			}
		}

		public ChangedSlotsInventoryModel ChangedSlotsInventoryModel
		{
			[CompilerGenerated]
			get
			{
				return _003CChangedSlotsInventoryModel_003Ek__BackingField;
			}
		}

		public VehicleTrunkInventoriesModel InventoriesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoriesModel_003Ek__BackingField;
			}
		}

		public PlotVehicleTrunkEntityModel(int id, PlotVehicleTrunkModel model)
			: base(0)
		{
		}
	}
}
