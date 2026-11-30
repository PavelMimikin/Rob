using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoChargeWorkbench
{
	[BinarySerializable]
	public class CargoChargeWorkbenchTypeDescription : MyEnumItem
	{
		public CargoChargeWorkbenchTypeDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
