using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.LootNode
{
	[BinarySerializable]
	public class LootNodeConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxSteps_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTakeTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CUnlockTime_003Ek__BackingField;

		public int MaxSteps
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxSteps_003Ek__BackingField;
			}
		}

		public long TakeTime
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeTime_003Ek__BackingField;
			}
		}

		public long UnlockTime
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockTime_003Ek__BackingField;
			}
		}

		public LootNodeConfig(int maxSteps, long takeTime, long unlockTime)
		{
		}
	}
}
