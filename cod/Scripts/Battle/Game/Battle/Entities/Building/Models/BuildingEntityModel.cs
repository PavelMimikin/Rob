using System.Runtime.CompilerServices;
using Game.Battle.EntityModel;
using Models.Models.BuildingModel;
using Models.Models.RegionUserSettlement;
using Models.References;
using Models.References.Location;
using Models.References.Realm;

namespace Game.Battle.Entities.Building.Models
{
	public class BuildingEntityModel : Game.Battle.EntityModel.EntityModel
	{
		[CompilerGenerated]
		private readonly IBuildingModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingClientModel _003CClientModel_003Ek__BackingField;

		public IBuildingModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public BuildingClientModel ClientModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClientModel_003Ek__BackingField;
			}
		}

		public BuildingEntityModel(int id, IBuildingModel serverModel, LocationDescription locationDescription, SectorDescription sectorDescription, BattleModeDescription battleMode, RegionUserSettlementModel settlementModel)
			: base(0)
		{
		}
	}
}
