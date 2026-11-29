using Game.Battle.EntityModel;
using Game.Battle.TraderInventory;
using Models.Models.RegionUserSettlement;
using Models.Models.VigilantNpc;
using Models.References;
using Models.References.Location;
using Models.References.Location.LocationTraders;
using Models.References.Realm;

namespace Game.Battle.Entities.Npc;

public class BattleNpcModel : IEntityModel
{
	public readonly VigilantNpcModel VigilantNpcModel;

	public readonly TraderInventoryModel TraderInventoryModel;

	public LocationNpcDescription NpcDescription { get; }

	public bool IsTrader => false;

	public bool IsVigilant => false;

	public int Id => 0;

	public BattleNpcModel(LocationNpcDescription npcDescription, LocationDescription locationDescription, SectorDescription sectorDescription, BattleModeDescription battleMode, RegionUserSettlementModel settlementModel, VigilantNpcModel vigilantNpcModel = null)
	{
	}
}
