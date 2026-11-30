using System.Collections.Generic;
using Core.Updater;
using Models.Models.PositionModel;
using UnityEngine;

namespace Game.Battle.BattleDebug.DebugId.Updaters
{
	public class DebugDrawPointUpdater : IUpdater
	{
		private readonly Color _color;

		private readonly List<IPositionModel> _positions;

		private readonly List<Vector3> _vectors;

		public DebugDrawPointUpdater(Vector3 vector)
		{
		}

		public DebugDrawPointUpdater(Color color, Vector3 vector)
		{
		}

		public DebugDrawPointUpdater(IPositionModel position)
		{
		}

		public DebugDrawPointUpdater(Color color, IPositionModel position)
		{
		}

		public DebugDrawPointUpdater(IEnumerable<IPositionModel> positions = null, IEnumerable<Vector3> vectors = null)
		{
		}

		public DebugDrawPointUpdater(Color color, IEnumerable<IPositionModel> positions = null, IEnumerable<Vector3> vectors = null)
		{
		}

		public void Update()
		{
		}
	}
}
