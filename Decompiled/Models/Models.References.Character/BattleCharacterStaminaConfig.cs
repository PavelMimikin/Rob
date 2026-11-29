using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class BattleCharacterStaminaConfig
{
	public int WasteSpeedPerSecond { get; }

	public int RecoverySpeedPerSecond { get; }

	public long RecoveryDelay { get; }

	public int DamagePerSecond { get; }

	public int MaxAmount { get; }

	public BattleCharacterStaminaConfig(int wasteSpeedPerSecond, int recoverySpeedPerSecond, long recoveryDelay, int damagePerSecond, int maxAmount)
	{
	}
}
