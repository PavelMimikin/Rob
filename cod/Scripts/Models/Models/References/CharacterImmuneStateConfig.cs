using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class CharacterImmuneStateConfig
	{
		[CompilerGenerated]
		private readonly long _003CDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CDurationAfterInterrupt_003Ek__BackingField;

		public long Duration
		{
			[CompilerGenerated]
			get
			{
				return _003CDuration_003Ek__BackingField;
			}
		}

		public long DurationAfterInterrupt
		{
			[CompilerGenerated]
			get
			{
				return _003CDurationAfterInterrupt_003Ek__BackingField;
			}
		}

		public CharacterImmuneStateConfig(long duration, long durationAfterInterrupt)
		{
		}
	}
}
