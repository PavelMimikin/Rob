using Core.Updater;

namespace Game.Global.CustomizeScene
{
	public class CustomizeSceneYawRotationInputUpdater : IUpdater
	{
		private readonly CharacterRotationModel _characterRotationModel;

		private readonly SceneRotationInputModel _sceneRotationInputModel;

		private CustomizeSceneRotationModel _lastYawRotationModel;

		private bool _wasDraggedLastFrame;

		public CustomizeSceneYawRotationInputUpdater(CharacterRotationModel characterRotationModel, SceneRotationInputModel sceneRotationInputModel)
		{
		}

		public void Update()
		{
		}
	}
}
