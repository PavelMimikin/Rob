using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Shelving
{
	[BinarySerializable]
	public class ShelvingSlotDescription : MyEnumItem
	{
		public ShelvingSlotDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
