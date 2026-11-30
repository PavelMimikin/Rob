using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoWorkbench
{
	[BinarySerializable]
	public class PlotBuildingCargoWorkbenchSlotDescription : MyEnumItem
	{
		public PlotBuildingCargoWorkbenchSlotDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
