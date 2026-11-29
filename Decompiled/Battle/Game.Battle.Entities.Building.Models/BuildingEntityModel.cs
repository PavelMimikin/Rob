using Game.Battle.EntityModel;
using Models.Models.BuildingModel;
using Models.Models.RegionUserSettlement;
using Models.References;
using Models.References.Location;
using Models.References.Realm;

namespace Game.Battle.Entities.Building.Models;

public class BuildingEntityModel : Game.Battle.EntityModel.EntityModel
{
	public IBuildingModel ServerModel { get; }

	public BuildingClientModel ClientModel { get; }

	public BuildingEntityModel(int id, IBuildingModel serverModel, LocationDescription locationDescription, SectorDescription sectorDescription, BattleModeDescription battleMode, RegionUserSettlementModel settlementModel)
		: base(0)
	{
	}
}
