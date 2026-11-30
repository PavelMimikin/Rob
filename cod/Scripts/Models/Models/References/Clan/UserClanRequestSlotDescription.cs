using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Clan
{
	[BinarySerializable]
	public class UserClanRequestSlotDescription : MyEnumItem
	{
		public UserClanRequestSlotDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
