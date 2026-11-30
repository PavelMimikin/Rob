using Core.Updater;
using Game.Global.UI.Camera;
using Game.Realm.Sectors;
using UnityEngine;

namespace Game.Realm.Map.Camera
{
	public class MapSceneSelectionInputUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly CameraClickInputView _clickInputView;

		private readonly RealmGridView _realmGridView;

		private readonly Camera _camera;

		public MapSceneSelectionInputUpdater(RealmModel realmModel, CameraClickInputView clickInputView, RealmGridView realmGridView, Camera camera)
		{
		}

		public void Update()
		{
		}
	}
}
