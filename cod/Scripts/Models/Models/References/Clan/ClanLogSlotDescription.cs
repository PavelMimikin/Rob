using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Clan
{
	[BinarySerializable]
	public class ClanLogSlotDescription : MyEnumItem
	{
		public ClanLogSlotDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
