using System.Collections.Generic;
using Game.Battle.Entities.Npc;
using Models.Models.BuildingModel;
using Models.Models.RegionUserSettlement;
using Models.References;
using Models.References.Location;
using Models.References.Realm;

namespace Game.Battle.Entities.Building.Models;

public class BuildingClientModel
{
	private readonly List<BattleNpcModel> _battleNPCs;

	private readonly List<LootNodeEntityModel> _lootNodes;

	private readonly List<RandomLootEntityModel> _randomLoots;

	private readonly List<StaticLootEntityModel> _staticLoots;

	public IEnumerable<BattleNpcModel> BattleNPCs => null;

	public IEnumerable<LootNodeEntityModel> LootNodes => null;

	public IEnumerable<RandomLootEntityModel> RandomLoots => null;

	public IEnumerable<StaticLootEntityModel> StaticLoots => null;

	public BuildingClientModel(IBuildingModel serverModel, LocationDescription locationDescription, SectorDescription sectorDescription, BattleModeDescription battleMode, RegionUserSettlementModel settlementModel)
	{
	}
}
