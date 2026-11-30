using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Cop
{
	[BinarySerializable]
	public class CopCustomizeDescription : MyEnumItem
	{
		public CopCustomizeDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
