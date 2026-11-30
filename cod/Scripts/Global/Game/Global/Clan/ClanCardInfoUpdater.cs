using Core.Updater;
using Game.Global.Clan.Model;

namespace Game.Global.Clan
{
	public class ClanCardInfoUpdater : IUpdater
	{
		private readonly ClanCardInfoView _view;

		private readonly ClanModel _clanModel;

		private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions;

		public ClanCardInfoUpdater(ClanCardInfoView view, ClanModel clanModel, ClanEmblemViewDescriptions clanEmblemViewDescriptions)
		{
		}

		public void Update()
		{
		}
	}
}
