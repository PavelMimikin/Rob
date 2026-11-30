using Core.Updater;
using Models.Models.ClanBattle;
using Models.References.ClanBattle;
using Models.References.Location;

namespace Game.Battle.ClanBattle
{
	public class PlayerInsideFlagZoneModelUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly LocationDescription _location;

		private readonly ClanBattleModel _clanBattleModel;

		private LocationClanBattleConquestObjectDescription _conquestObjectDescription;

		public PlayerInsideFlagZoneModelUpdater(IBattleEntitiesModel battleEntitiesModel, LocationDescription location, ClanBattleModel clanBattleModel)
		{
		}

		public void Update()
		{
		}
	}
}
