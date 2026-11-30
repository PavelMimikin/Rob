using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class ArmorDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CSegmentsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBlockingRate_003Ek__BackingField;

		public int SegmentsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CSegmentsCount_003Ek__BackingField;
			}
		}

		public float BlockingRate
		{
			[CompilerGenerated]
			get
			{
				return _003CBlockingRate_003Ek__BackingField;
			}
		}

		public ArmorDescription(string id, int index, int segmentsCount, float blockingRate)
			: base(null, 0)
		{
		}
	}
}
