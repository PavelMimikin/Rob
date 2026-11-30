using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Data.Dictionary;
using Models.Data;
using Models.Models.CargoInventory;
using Models.Models.CargoInventorySlot;
using Models.References.CargoInventory;

namespace Models.Models.CargoInventoryPages
{
	public class CargoInventoryPagesModel : IEnumerable<CargoInventoryModel>, IEnumerable
	{
		private readonly DictionaryData<int, CargoInventoryData> _data;

		private readonly CargoInventoryDescription _cargoInventoryDescription;

		private readonly int _maxPagesCount;

		private readonly Dictionary<int, CargoInventoryModel> _inventories;

		private readonly Dictionary<CargoInventoryModel, int> _pageIndexes;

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

		public CargoInventoryModel this[int pageIndex]
		{
			get
			{
				return null;
			}
		}

		public CargoInventoryPagesModel(DictionaryData<int, CargoInventoryData> data, CargoInventoryDescription cargoInventoryDescription, int maxPagesCount)
		{
		}

		public bool IsEmpty()
		{
			return false;
		}

		public bool TryGetNotEmptySlot(out CargoInventorySlotModel slot)
		{
			slot = null;
			return false;
		}

		public CargoInventoryModel AddPage()
		{
			return null;
		}

		private CargoInventoryModel Add(int pageIndex, CargoInventoryData inventoryData)
		{
			return null;
		}

		public bool TryGetPageIndex(CargoInventoryModel inventoryModel, out int pageIndex)
		{
			pageIndex = default(int);
			return false;
		}

		public void Clear()
		{
		}

		public IEnumerator<CargoInventoryModel> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
