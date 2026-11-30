using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class RestoreArmorDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CSegmentsCount_003Ek__BackingField;

		public int SegmentsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CSegmentsCount_003Ek__BackingField;
			}
		}

		public RestoreArmorDescription(string id, int index, int segmentsCount)
			: base(null, 0)
		{
		}
	}
}
