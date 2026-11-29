using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Global.Codex;

public class CodexBuffsDescription : EnumItem
{
	private static readonly Enum<CodexBuffsDescription> _enum;

	public static ReadOnlyEnum<CodexBuffsDescription> Enum => null;

	public static CodexBuffsDescription Civilian { get; }

	public static CodexBuffsDescription Cop { get; }

	public static CodexBuffsDescription Robber { get; }

	public static CodexBuffsDescription OutsideLaw { get; }

	public static CodexBuffsDescription SafeZone { get; }

	public static CodexBuffsDescription CopCry { get; }

	public static CodexBuffsDescription Siren { get; }

	public static CodexBuffsDescription CopReinforcement { get; }

	public static CodexBuffsDescription Surrender { get; }

	public static CodexBuffsDescription Arrested { get; }

	public static CodexBuffsDescription TrafficViolations { get; }

	public static CodexBuffsDescription HoldingCell { get; }

	public static CodexBuffsDescription FakeLootDropAmount { get; }

	public static CodexBuffsDescription SellingItemBonus { get; }

	public static CodexBuffsDescription SellingCargoBonus { get; }

	public static CodexBuffsDescription Wanted { get; }

	public static CodexBuffsDescription Immunities { get; }

	public static CodexBuffsDescription Knockout { get; }

	public static CodexBuffsDescription PlayerPlot { get; }

	public static CodexBuffsDescription EnemyPlot { get; }

	public static CodexBuffsDescription HardMode { get; }

	public static CodexBuffsDescription DuoMode { get; }

	public static CodexBuffsDescription ChatRestriction { get; }

	private CodexBuffsDescription(string id)
		: base(null, 0)
	{
	}
}
