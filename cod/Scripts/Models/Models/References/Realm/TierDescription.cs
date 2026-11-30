using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class TierDescription : MyEnumItem
	{
		public TierDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
