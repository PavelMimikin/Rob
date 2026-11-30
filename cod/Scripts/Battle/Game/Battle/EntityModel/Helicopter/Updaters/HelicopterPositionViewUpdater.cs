using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.EntityModel.Helicopter.Views;

namespace Game.Battle.EntityModel.Helicopter.Updaters
{
	public class HelicopterPositionViewUpdater : IUpdater
	{
		private readonly IMovementModel _positionModel;

		private readonly HelicopterEntityView _view;

		public HelicopterPositionViewUpdater(IMovementModel positionModel, HelicopterEntityView view)
		{
		}

		public void Update()
		{
		}
	}
}
