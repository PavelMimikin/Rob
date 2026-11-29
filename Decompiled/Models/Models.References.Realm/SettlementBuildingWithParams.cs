using System;
using Models.References.SettlementBuilding;
using References.Attributes;

namespace Models.References.Realm;

[BinarySerializable]
public class SettlementBuildingWithParams
{
	public Func<SettlementBuildingDescription> SettlementBuildingFunc { get; }

	public SettlementBuildingDescription SettlementBuilding => null;

	public SettlementBuildingParams SettlementBuildingParams { get; }

	public SettlementBuildingWithParams(Func<SettlementBuildingDescription> settlementBuildingFunc, SettlementBuildingParams settlementBuildingParams)
	{
	}

	public static SettlementBuildingWithParams New(SettlementBuildingDescription settlementBuilding, SettlementBuildingBonusDescription bonus)
	{
		return null;
	}
}
