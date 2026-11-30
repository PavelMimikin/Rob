using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class SectorDescription : MyEnumItem
	{
		public SectorDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
