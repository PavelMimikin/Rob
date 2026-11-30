using Core.Updater;
using Game.Common;
using Game.Global.Chat;
using Game.Global.Sectors;
using Models.Models.ClanBattle;
using Models.References.Realm;
using UI;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleChatGreetingsUpdater : IUpdater
	{
		private readonly ClanBattleModel _clanBattleModel;

		private readonly SystemChatMessageSource _rulesSource;

		private readonly SectorsViewDescription _sectorsViewDescription;

		private readonly Text<string> _greetings;

		private SectorDescription _sectorDescription;

		public ClanBattleChatGreetingsUpdater(BattleModel battleModel, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
