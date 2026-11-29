using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class BattleCharacterAnimatorConfig
{
	public long NativeMotionMaxDuration { get; }

	public BattleCharacterAnimatorConfig(long nativeMotionMaxDuration)
	{
	}
}
