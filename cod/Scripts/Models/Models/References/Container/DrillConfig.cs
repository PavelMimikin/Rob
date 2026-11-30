using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Container
{
	[BinarySerializable]
	public class DrillConfig
	{
		[CompilerGenerated]
		private readonly long _003CSetDrillTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CRemoveDrillTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRemoveDrillCoinsReward_003Ek__BackingField;

		public long SetDrillTime
		{
			[CompilerGenerated]
			get
			{
				return _003CSetDrillTime_003Ek__BackingField;
			}
		}

		public long RemoveDrillTime
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoveDrillTime_003Ek__BackingField;
			}
		}

		public int RemoveDrillCoinsReward
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoveDrillCoinsReward_003Ek__BackingField;
			}
		}

		public DrillConfig(long setDrillTime, long removeDrillTime, int removeDrillCoinsReward)
		{
		}
	}
}
