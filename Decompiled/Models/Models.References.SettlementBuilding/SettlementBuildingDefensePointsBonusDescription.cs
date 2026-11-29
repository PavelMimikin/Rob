using References.Attributes;

namespace Models.References.SettlementBuilding;

[BinarySerializable]
public class SettlementBuildingDefensePointsBonusDescription
{
	public int MainBuildingPoints { get; }

	public int OutbuildingPoints { get; }

	public int CompoundWallPoints { get; }

	public int SettlementLocationEntityPoints { get; }

	public SettlementBuildingDefensePointsBonusDescription(int mainBuildingPoints, int outbuildingPoints, int compoundWallPoints, int settlementLocationEntityPoints)
	{
	}
}
