using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.FirstAidCabinet
{
	[BinarySerializable]
	public class FirstAidCabinetSlotDescription : MyEnumItem
	{
		public FirstAidCabinetSlotDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
