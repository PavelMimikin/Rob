using Framework.Replication.Enum;
using Models.References.DefenseBlock;

namespace Models.ReferencesProject.Descriptions.DefenseBlock;

public static class DefenseBlockDescriptions
{
	private static readonly Enum<DefenseBlockDescription> _enum;

	public static ReadOnlyEnum<DefenseBlockDescription> Enum => null;

	public static DefenseBlockDescription Home0 { get; }

	public static DefenseBlockDescription Home1 { get; }

	public static DefenseBlockDescription Home2 { get; }

	public static DefenseBlockDescription CarGarage0 { get; }

	public static DefenseBlockDescription CarGarage1 { get; }

	public static DefenseBlockDescription Storage1 { get; }

	public static DefenseBlockDescription Workshop1 { get; }

	public static DefenseBlockDescription CompoundWall1 { get; }

	public static DefenseBlockDescription CompoundWall2 { get; }

	public static DefenseBlockDescription CompoundWall3 { get; }

	public static DefenseBlockDescription CryptoFarm1 { get; }

	public static DefenseBlockDescription NarcoFarm1 { get; }

	public static DefenseBlockDescription MethLab1 { get; }

	public static DefenseBlockDescription SettlementGate1 { get; }

	private static DefenseBlockDescription New(string id, int defenseModuleSlotsCount, int specialModuleSlotsCount, int baseDefensePoints)
	{
		return null;
	}
}
