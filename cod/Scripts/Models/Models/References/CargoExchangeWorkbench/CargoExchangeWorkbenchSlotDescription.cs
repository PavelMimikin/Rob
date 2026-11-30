using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoExchangeWorkbench
{
	[BinarySerializable]
	public class CargoExchangeWorkbenchSlotDescription : MyEnumItem
	{
		public CargoExchangeWorkbenchSlotDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
