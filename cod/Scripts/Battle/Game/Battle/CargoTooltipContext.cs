using Game.Global.UI;
using Models.Models.CargoInventorySlot;

namespace Game.Battle
{
	public class CargoTooltipContext : ITooltipContext
	{
		public CargoInventorySlotModel CargoSlotModel;

		public CargoTooltipContext(CargoInventorySlotModel cargoSlotModel)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
