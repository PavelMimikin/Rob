using Models.References.SettlementBuilding;
using References.Attributes;

namespace Models.References.Realm;

[BinarySerializable]
public class SettlementBuildingParams
{
	public SettlementBuildingBonusDescription Bonus { get; }

	public SettlementBuildingParams(SettlementBuildingBonusDescription bonus)
	{
	}
}
