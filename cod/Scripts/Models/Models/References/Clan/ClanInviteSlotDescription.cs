using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Clan
{
	[BinarySerializable]
	public class ClanInviteSlotDescription : MyEnumItem
	{
		public ClanInviteSlotDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
