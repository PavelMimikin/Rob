using System.Runtime.CompilerServices;
using Models.Data.Settlement.PlotContainer;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;
using Models.References.PlotContainers;

namespace Models.Models.PlotContainerInventory
{
	public class PlotContainerInventoryModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryModel _003CInventoryModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryRevealIdModel _003CInventoryRevealIdModel_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public IInventoryModel InventoryModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryModel_003Ek__BackingField;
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

		public PlotContainerInventoryModel(int id, PlotContainerInventoryData data, PlotContainerDescription plotContainerDescription)
		{
		}
	}
}
