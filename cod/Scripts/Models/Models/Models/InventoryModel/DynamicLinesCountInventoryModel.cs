using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Inventory;

namespace Models.Models.InventoryModel
{
	public class DynamicLinesCountInventoryModel : InventoryModel
	{
		private readonly IPrimitiveData<int> _lineCount;

		private readonly IPrimitiveData<int> _takeOnlyLinesCount;

		public override int LinesCount
		{
			get
			{
				return 0;
			}
		}

		public override int TakeOnlyLinesCount
		{
			get
			{
				return 0;
			}
		}

		public DynamicLinesCountInventoryModel(InventoryData data, InventoryCellsSizeDescription inventoryCellsSizeDescription, IPrimitiveData<int> lineCount, IPrimitiveData<int> takeOnlyLinesCount = null)
			: base(null, null)
		{
		}

		public void SetLineCount(int lineCount)
		{
		}

		public void SetTakeOnlyLinesCount(int takeOnlyLinesCount)
		{
		}
	}
}
