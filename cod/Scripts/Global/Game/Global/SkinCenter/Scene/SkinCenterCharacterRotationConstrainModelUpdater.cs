using Core.Updater;
using Game.Global.CustomizeScene;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterCharacterRotationConstrainModelUpdater : IUpdater
	{
		private readonly CustomizeSceneRotationModel _rotationModel;

		private readonly SkinCenterRotationConstrainView _constrainView;

		public SkinCenterCharacterRotationConstrainModelUpdater(CustomizeSceneRotationModel rotationModel, SkinCenterRotationConstrainView constrainView)
		{
		}

		public void Update()
		{
		}
	}
}
