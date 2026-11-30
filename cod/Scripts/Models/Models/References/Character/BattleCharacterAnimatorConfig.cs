using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Character
{
	[BinarySerializable]
	public class BattleCharacterAnimatorConfig
	{
		[CompilerGenerated]
		private readonly long _003CNativeMotionMaxDuration_003Ek__BackingField;

		public long NativeMotionMaxDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CNativeMotionMaxDuration_003Ek__BackingField;
			}
		}

		public BattleCharacterAnimatorConfig(long nativeMotionMaxDuration)
		{
		}
	}
}
