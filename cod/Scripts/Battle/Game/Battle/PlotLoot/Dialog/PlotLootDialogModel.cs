using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Inventory.Pages;
using Game.Battle.PlotLoot.Dialog.View;
using Models.Models.CargoInventoryPages;
using Models.Models.InventoryPages;

namespace Game.Battle.PlotLoot.Dialog
{
	public class PlotLootDialogModel
	{
		[CompilerGenerated]
		private readonly ItemInventoryPaginatorModel _003CItemPaginatorModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryPaginatorModel _003CCargoPaginatorModel_003Ek__BackingField;

		private readonly Dictionary<PlotLootTab, int> _tabItemCounts;

		public PlotLootTab CurrentTab { get; private set; }

		public ItemInventoryPaginatorModel ItemPaginatorModel
		{
			[CompilerGenerated]
			get
			{
				return _003CItemPaginatorModel_003Ek__BackingField;
			}
		}

		public CargoInventoryPaginatorModel CargoPaginatorModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoPaginatorModel_003Ek__BackingField;
			}
		}

		public bool IsTakeAllAvailable
		{
			get
			{
				return false;
			}
		}

		public PlotLootDialogModel(InventoryPagesModel inventoryPagesModel, CargoInventoryPagesModel cargoInventoryPagesModel, int[] pagesEntitiesIds)
		{
		}

		public void SetTab(PlotLootTab currentTab)
		{
		}

		public void SetCount(PlotLootTab tab, int count)
		{
		}

		public int GetCount(PlotLootTab tab)
		{
			return 0;
		}
	}
}
