using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.TimeEffect
{
	[BinarySerializable]
	public class TimeEffectTypeDescription : MyEnumItem
	{
		public TimeEffectTypeDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
