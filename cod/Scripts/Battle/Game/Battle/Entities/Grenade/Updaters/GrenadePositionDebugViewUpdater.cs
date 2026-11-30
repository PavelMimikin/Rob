using System.Collections.Generic;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using UnityEngine;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadePositionDebugViewUpdater : IUpdater
	{
		private readonly SetMovementModel _setMovement;

		private readonly bool _enabled;

		private readonly Color _positionColor;

		private readonly List<Vector3> _trajectory;

		private readonly Color _trajectoryColor;

		public GrenadePositionDebugViewUpdater(SetMovementModel setMovement, bool enabled)
		{
		}

		public void Update()
		{
		}
	}
}
