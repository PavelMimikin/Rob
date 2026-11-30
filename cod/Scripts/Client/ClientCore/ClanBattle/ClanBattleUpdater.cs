using ClientCore.Utils;
using Models.Models.ClanBattle;
using Models.Models.ClanBattleTeamZones;
using Models.References.ClanBattle;

namespace ClientCore.ClanBattle
{
	public class ClanBattleUpdater : IClientUpdater
	{
		private readonly ClanBattleModel _clanBattleModel;

		private readonly ClanBattleTeamZonesModel _clanBattleTeamZonesModel;

		private ClanBattlePhaseDescription _oldPhase;

		public ClanBattleUpdater(ClanBattleModel clanBattleModel, ClanBattleTeamZonesModel clanBattleTeamZonesModel)
		{
		}

		public void Update()
		{
		}
	}
}
