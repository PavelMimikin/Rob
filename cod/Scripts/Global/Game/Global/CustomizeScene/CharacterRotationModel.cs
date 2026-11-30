namespace Game.Global.CustomizeScene
{
	public class CharacterRotationModel
	{
		private CustomizeSceneRotationModel _rotationModel;

		private ICustomizeSceneRotationView _rotationView;

		public bool TryGetCharacterRotation(out CustomizeSceneRotationModel rotationModel, out ICustomizeSceneRotationView rotationView)
		{
			rotationModel = null;
			rotationView = null;
			return false;
		}

		public void SetCharacterRotation(CustomizeSceneRotationModel rotationModel, ICustomizeSceneRotationView rotationView)
		{
		}
	}
}
