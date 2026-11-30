using Core.Updater;
using Game.Realm.Map.Camera;

namespace Game.Realm.Detail
{
	public class RealmDetailModelUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly MapCameraSettingsViewDescription _cameraSettings;

		public RealmDetailModelUpdater(RealmModel realmModel, MapCameraSettingsViewDescription cameraSettings)
		{
		}

		public void Update()
		{
		}
	}
}
