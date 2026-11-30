using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Clan
{
	[BinarySerializable]
	public class ClanMemberSlotDescription : MyEnumItem
	{
		public ClanMemberSlotDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
