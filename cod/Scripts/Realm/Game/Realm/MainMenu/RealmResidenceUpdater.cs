using Core.Updater;
using Framework.Core.Now;
using Game.Global.PlayerPrefsFile;

namespace Game.Realm.MainMenu
{
	public class RealmResidenceUpdater : IUpdater
	{
		private readonly PlayerPrefsModel _playerPrefsModel;

		private readonly INow _now;

		public RealmResidenceUpdater(PlayerPrefsModel playerPrefsModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
