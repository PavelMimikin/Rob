using System.Runtime.CompilerServices;
using Models.Models.InventoryModel;
using Models.Models.InventoryPages;

namespace Game.Battle.Inventory.Pages
{
	public sealed class ItemInventoryPaginatorModel : InventoryPaginatorModel
	{
		private readonly InventoryPagesModel _pagesModel;

		[CompilerGenerated]
		private readonly int[] _003CPagesEntitiesIds_003Ek__BackingField;

		public int[] PagesEntitiesIds
		{
			[CompilerGenerated]
			get
			{
				return _003CPagesEntitiesIds_003Ek__BackingField;
			}
		}

		public override bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public bool TryGetCurrentPage(out IInventoryModel inventoryModel, out int entityId)
		{
			inventoryModel = null;
			entityId = default(int);
			return false;
		}

		public ItemInventoryPaginatorModel(InventoryPagesModel pagesModel, int[] pagesEntitiesIds)
			: base(0)
		{
		}

		public IInventoryModel GetPageModel(int pageIndex)
		{
			return null;
		}
	}
}
