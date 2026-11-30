using Core.Updater;
using Framework.Core.Now;
using Game.Global.Clan.Model;

namespace Game.Global.Clan.ClanShowdown
{
	public class ClanShowdownIconViewUpdater : IUpdater
	{
		private const long _littleTimeLeft = 30000L;

		private readonly ClanModel _clanModel;

		private readonly INow _now;

		private readonly ClanShowdownIconUiView _view;

		private bool _isBlinking;

		public ClanShowdownIconViewUpdater(ClanModel clanModel, INow now, ClanShowdownIconUiView view)
		{
		}

		public void Update()
		{
		}
	}
}
