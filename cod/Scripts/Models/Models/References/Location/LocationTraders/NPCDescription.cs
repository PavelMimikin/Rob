using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Location.LocationTraders
{
	[BinarySerializable]
	public class NPCDescription : MyEnumItem
	{
		public NPCDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
