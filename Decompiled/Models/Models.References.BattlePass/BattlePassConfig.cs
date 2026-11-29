using References.Attributes;

namespace Models.References.BattlePass;

[BinarySerializable]
public class BattlePassConfig
{
	public int MaxPoints { get; }

	public bool IsEnabled { get; }

	public BattlePassConfig(int maxPoints, bool isEnabled)
	{
	}
}
