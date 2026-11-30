using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class RegionClusterDescription : MyEnumItem
	{
		public RegionClusterDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
