using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoOpenWorkbench
{
	[BinarySerializable]
	public class CargoWorkbenchTypeDescription : MyEnumItem
	{
		public CargoWorkbenchTypeDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
