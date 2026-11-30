using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Safe
{
	[BinarySerializable]
	public class CloseSafeDoorConfig
	{
		[CompilerGenerated]
		private readonly long _003CCloseSafeTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCloseSafeCoinsReward_003Ek__BackingField;

		public long CloseSafeTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCloseSafeTime_003Ek__BackingField;
			}
		}

		public int CloseSafeCoinsReward
		{
			[CompilerGenerated]
			get
			{
				return _003CCloseSafeCoinsReward_003Ek__BackingField;
			}
		}

		public CloseSafeDoorConfig(long closeSafeTime, int closeSafeCoinsReward)
		{
		}
	}
}
