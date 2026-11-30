using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UI.Paginator;

namespace Game.Battle.Inventory.Pages
{
	public abstract class InventoryPaginatorModel : IPaginatorModel
	{
		[CompilerGenerated]
		private readonly int _003CTotalPages_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<int> _003CFilledPages_003Ek__BackingField;

		public int PageIndex { get; private set; }

		public int TotalPages
		{
			[CompilerGenerated]
			get
			{
				return _003CTotalPages_003Ek__BackingField;
			}
		}

		public List<int> FilledPages
		{
			[CompilerGenerated]
			get
			{
				return _003CFilledPages_003Ek__BackingField;
			}
		}

		public abstract bool IsEmpty { get; }

		protected InventoryPaginatorModel(int pagesCount)
		{
		}

		public void Next()
		{
		}

		public void Previous()
		{
		}

		public void GoTo(int pageIndex)
		{
		}

		public bool HasItemsOnPage(int pageIndex)
		{
			return false;
		}
	}
}
