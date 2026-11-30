using Core.Updater;
using Game.Global.Models;

namespace Game.Global.PlayerPrefsFile
{
	public class PlayerPrefsRealmStateUpdater : IUpdater
	{
		private readonly RegionUserModel _regionUserModel;

		private readonly PlayerPrefsModel _playerPrefsModel;

		private readonly ISerializedModel _playerPrefsSerialized;

		private bool _isRealmLoaded;

		public PlayerPrefsRealmStateUpdater(RegionUserModel regionUserModel, PlayerPrefsModel playerPrefsModel)
		{
		}

		public void Update()
		{
		}
	}
}
