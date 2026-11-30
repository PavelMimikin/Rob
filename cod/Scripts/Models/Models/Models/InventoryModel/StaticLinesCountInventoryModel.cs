using Models.Data;
using Models.References.Inventory;

namespace Models.Models.InventoryModel
{
	public class StaticLinesCountInventoryModel : InventoryModel
	{
		public override int LinesCount
		{
			get
			{
				return 0;
			}
		}

		public StaticLinesCountInventoryModel(InventoryData data, InventoryCellsSizeDescription inventoryCellsSizeDescription)
			: base(null, null)
		{
		}
	}
}
