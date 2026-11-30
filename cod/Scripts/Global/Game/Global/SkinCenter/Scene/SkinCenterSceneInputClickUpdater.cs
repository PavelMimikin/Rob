using Core.Updater;
using Game.Global.CustomizeScene;
using Game.Global.SkinCenter.UI.Models;
using Game.Shared.Models;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterSceneInputClickUpdater : IUpdater
	{
		private const float _maxDistance = 100f;

		private const string _customizeLayerName = "Customize";

		private readonly SkinCenterSceneView _sceneView;

		private readonly SkinCenterSceneModel _skinCenterDialogModel;

		private readonly SceneRotationInputModel _swipeCharacterModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly int _layerMask;

		public SkinCenterSceneInputClickUpdater(SkinCenterSceneView sceneView, SkinCenterSceneModel skinCenterDialogModel, GlobalUISoundModel uiSoundModel)
		{
		}

		public void Update()
		{
		}
	}
}
