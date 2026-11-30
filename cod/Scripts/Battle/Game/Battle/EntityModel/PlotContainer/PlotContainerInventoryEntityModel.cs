using System.Runtime.CompilerServices;
using Game.Battle.Entities.Player.Models;
using Game.Battle.Inventory;
using Models.Models.PlotContainerInventory;

namespace Game.Battle.EntityModel.PlotContainer
{
	public class PlotContainerInventoryEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly PlotContainerInventoryModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BusySlotsModel _003CBusySlotsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChangedSlotsInventoryModel _003CChangedSlotsInventoryModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryShadowAreaModel _003CShadowAreaModel_003Ek__BackingField;

		public PlotContainerInventoryModel ServerModel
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

		public InventoryShadowAreaModel ShadowAreaModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShadowAreaModel_003Ek__BackingField;
			}
		}

		public PlotContainerInventoryEntityModel(int id, PlotContainerInventoryModel model)
			: base(0)
		{
		}
	}
}
