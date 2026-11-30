using Models.Data;
using Models.References.CargoInventory;

namespace Models.Models.CargoInventory
{
	public class StaticSlotsCargoInventoryModel : CargoInventoryModel
	{
		private readonly int _slotsCount;

		public override int MaxSlotsCount
		{
			get
			{
				return 0;
			}
		}

		public override int SlotsCount
		{
			get
			{
				return 0;
			}
		}

		public StaticSlotsCargoInventoryModel(CargoInventoryData data, CargoInventoryDescription description)
			: base(null)
		{
		}

		public StaticSlotsCargoInventoryModel(CargoInventoryData data, int slotsCount)
			: base(null)
		{
		}
	}
}
