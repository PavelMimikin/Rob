using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.GrandHeist
{
	[BinarySerializable]
	public class GrandHeistDescription : MyEnumItem
	{
		public GrandHeistDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
