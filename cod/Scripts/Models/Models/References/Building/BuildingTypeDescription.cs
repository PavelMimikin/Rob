using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Building
{
	[BinarySerializable]
	public class BuildingTypeDescription : MyEnumItem
	{
		public BuildingTypeDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
