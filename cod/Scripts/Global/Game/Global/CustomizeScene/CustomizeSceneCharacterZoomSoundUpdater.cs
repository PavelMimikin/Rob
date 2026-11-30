using Core.Updater;
using Game.Shared.Models;

namespace Game.Global.CustomizeScene
{
	public class CustomizeSceneCharacterZoomSoundUpdater : IUpdater
	{
		private const float _characterZoomDiff = 0.5f;

		private readonly ZoomModel _zoomModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly float[] _characterLastZooms;

		private int _characterZoomIndex;

		public CustomizeSceneCharacterZoomSoundUpdater(ZoomModel zoomModel, GlobalUISoundModel uiSoundModel)
		{
		}

		public void Update()
		{
		}
	}
}
