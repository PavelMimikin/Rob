using Models.Models.ClanBattle;
using Models.Models.ClanBattleSpawnPoint;
using Models.References.Location;

namespace Models.Models.ClanBattleSpawnPoints
{
	public class ClanBattleSpawnPointsModel
	{
		private readonly LocationDescription _locationDescription;

		private readonly ClanBattleModel _clanBattleModel;

		private readonly ClanBattleSpawnPointModel _attackerSpawnPointModel;

		private readonly ClanBattleSpawnPointModel _defenderSpawnPointModel;

		public ClanBattleSpawnPointsModel(LocationDescription locationDescription, ClanBattleModel clanBattleModel)
		{
		}

		public LocationEnterPoint GetAttackerPoint()
		{
			return null;
		}

		public LocationEnterPoint GetDefenderPoint()
		{
			return null;
		}
	}
}
