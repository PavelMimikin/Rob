using System.Runtime.CompilerServices;
using Game.Battle.EntityModel;
using Game.Battle.TraderInventory;
using Models.Models.RegionUserSettlement;
using Models.Models.VigilantNpc;
using Models.References;
using Models.References.Location;
using Models.References.Location.LocationTraders;
using Models.References.Realm;

namespace Game.Battle.Entities.Npc
{
	public class BattleNpcModel : IEntityModel
	{
		[CompilerGenerated]
		private readonly LocationNpcDescription _003CNpcDescription_003Ek__BackingField;

		public readonly VigilantNpcModel VigilantNpcModel;

		public readonly TraderInventoryModel TraderInventoryModel;

		public LocationNpcDescription NpcDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CNpcDescription_003Ek__BackingField;
			}
		}

		public bool IsTrader
		{
			get
			{
				return false;
			}
		}

		public bool IsVigilant
		{
			get
			{
				return false;
			}
		}

		public int Id
		{
			get
			{
				return 0;
			}
		}

		public BattleNpcModel(LocationNpcDescription npcDescription, LocationDescription locationDescription, SectorDescription sectorDescription, BattleModeDescription battleMode, RegionUserSettlementModel settlementModel, VigilantNpcModel vigilantNpcModel = null)
		{
		}
	}
}
