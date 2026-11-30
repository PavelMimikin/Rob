using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Data.Dictionary;
using Models.Data;
using Models.Models.InventoryModel;

namespace Models.Models.InventoryPages
{
	public class InventoryPagesModel : IEnumerable<IInventoryModel>, IEnumerable
	{
		private readonly DictionaryData<int, InventoryData> _data;

		private readonly int _maxPagesCount;

		private readonly Dictionary<int, IInventoryModel> _inventories;

		private readonly Dictionary<IInventoryModel, int> _pageIndexes;

		public int PagesCount
		{
			get
			{
				return 0;
			}
		}

		public bool IsMaxPagesCount
		{
			get
			{
				return false;
			}
		}

		public IInventoryModel this[int pageIndex]
		{
			get
			{
				return null;
			}
		}

		public InventoryPagesModel(DictionaryData<int, InventoryData> data, int maxPagesCount)
		{
		}

		public bool IsEmpty()
		{
			return false;
		}

		public IInventoryModel AddPage()
		{
			return null;
		}

		private IInventoryModel AddPage(int pageIndex, InventoryData inventoryData)
		{
			return null;
		}

		public bool TryGetPageIndex(IInventoryModel inventoryModel, out int pageIndex)
		{
			pageIndex = default(int);
			return false;
		}

		public void Clear()
		{
		}

		public IEnumerator<IInventoryModel> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
