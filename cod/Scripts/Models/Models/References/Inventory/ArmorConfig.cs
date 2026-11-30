using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class ArmorConfig
	{
		[CompilerGenerated]
		private readonly int _003CSegmentAmount_003Ek__BackingField;

		public int SegmentAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CSegmentAmount_003Ek__BackingField;
			}
		}

		public ArmorConfig(int segmentAmount)
		{
		}

		public int CalculateRestoredAmount(int segmentsToAdd, int currentAmount, int maxSegmentsCount)
		{
			return 0;
		}
	}
}
