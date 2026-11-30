using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class PocketSlotDescription : MyEnumItem
	{
		public PocketSlotDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
