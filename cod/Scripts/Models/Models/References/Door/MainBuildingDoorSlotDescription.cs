using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Door
{
	[BinarySerializable]
	public class MainBuildingDoorSlotDescription : MyEnumItem
	{
		public MainBuildingDoorSlotDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
