using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class PlotCarSlotDescription : MyEnumItem
	{
		public PlotCarSlotDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
