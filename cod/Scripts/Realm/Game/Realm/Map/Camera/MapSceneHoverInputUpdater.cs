using Core.Updater;
using Game.Global.UI.Camera;
using Game.Realm.Map.Selection;
using Game.Realm.Sectors;
using UnityEngine;

namespace Game.Realm.Map.Camera
{
	public class MapSceneHoverInputUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly CameraHoverInputView _cameraInput;

		private readonly CameraDragInputView _cameraDragInput;

		private readonly RealmGridView _realmGridView;

		private readonly Camera _camera;

		public MapSceneHoverInputUpdater(RealmModel realmModel, CameraHoverInputView cameraInput, CameraDragInputView cameraDragInput, RealmGridView realmGridView, Camera camera)
		{
		}

		public void Update()
		{
		}

		private RealmSelection GetHoverByLocationMarker()
		{
			return null;
		}

		private RealmSelection GetHoverByHomeMarker()
		{
			return null;
		}
	}
}
