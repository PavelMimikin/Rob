using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoProductionWorkbench
{
	[BinarySerializable]
	public class CargoProductionWorkbenchRecipeDescription : MyEnumItem
	{
		public CargoProductionWorkbenchRecipeDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
