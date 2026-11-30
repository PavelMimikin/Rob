using Core.Updater;
using Game.Battle.EntityModel.Helicopter.Views;
using Game.Global.Character;

namespace Game.Battle.EntityModel.Helicopter.Updaters
{
	public class HelicopterOrientationViewUpdater : IUpdater
	{
		private readonly IRotationModel _rotationModel;

		private readonly HelicopterEntityView _view;

		public HelicopterOrientationViewUpdater(IRotationModel rotationModel, HelicopterEntityView view)
		{
		}

		public void Update()
		{
		}
	}
}
