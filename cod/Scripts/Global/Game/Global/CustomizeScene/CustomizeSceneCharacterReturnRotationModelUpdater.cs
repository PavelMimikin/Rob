using Core.Updater;

namespace Game.Global.CustomizeScene
{
	public class CustomizeSceneCharacterReturnRotationModelUpdater : IUpdater
	{
		private readonly CustomizeSceneRotationModel _rotationModel;

		private readonly ICustomizeSceneRotationView _rotationView;

		public CustomizeSceneCharacterReturnRotationModelUpdater(CustomizeSceneRotationModel rotationModel, ICustomizeSceneRotationView rotationView)
		{
		}

		public void Update()
		{
		}

		private void UpdateAutoReturn(float deltaTime)
		{
		}
	}
}
