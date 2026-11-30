using Models.Data;
using Models.Models.PrimitiveModel;

namespace Models.Models.InventoryModel
{
	public class VehicleInventoryModel : InventoryModel
	{
		private readonly int _startLinesCount;

		private readonly IPrimitiveModel<int> _additionalLinesModel;

		public override int LinesCount
		{
			get
			{
				return 0;
			}
		}

		public VehicleInventoryModel(InventoryData data, int startLinesCount, IPrimitiveModel<int> additionalLinesModel)
			: base(null, null)
		{
		}
	}
}
