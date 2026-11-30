using Core.Updater;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Movement
{
	public class CharacterPositionViewUpdater : IUpdater
	{
		private readonly IMovementModel _movementModel;

		private readonly CharacterMovementView _movementView;

		private readonly Color _color;

		private readonly Vector2 _rect;

		public CharacterPositionViewUpdater(IMovementModel movementModel, CharacterMovementView movementView, Color color)
		{
		}

		public void Update()
		{
		}
	}
}
