using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Movement;

namespace Game.Battle.Entities.Player.Updaters
{
	public class PlayerShaderGlobalPositionUpdater : IUpdater
	{
		private static readonly int PlayerCharacterPositionWs;

		private readonly IMovementModel _model;

		public PlayerShaderGlobalPositionUpdater(IMovementModel model)
		{
		}

		public void Update()
		{
		}
	}
}
