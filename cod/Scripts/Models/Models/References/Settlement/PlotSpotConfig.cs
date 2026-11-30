using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Settlement
{
	[BinarySerializable]
	public class PlotSpotConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxPresetsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CEmptyPresetIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxSpotsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CEmptySpotIndex_003Ek__BackingField;

		public int MaxPresetsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxPresetsCount_003Ek__BackingField;
			}
		}

		public int EmptyPresetIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CEmptyPresetIndex_003Ek__BackingField;
			}
		}

		public int MaxSpotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxSpotsCount_003Ek__BackingField;
			}
		}

		public int EmptySpotIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CEmptySpotIndex_003Ek__BackingField;
			}
		}

		public PlotSpotConfig(int maxPresetsCount, int emptyPresetIndex, int maxSpotsCount, int emptySpotIndex)
		{
		}
	}
}
