using System.Diagnostics;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class RecoilDebugModel
	{
		public Vector2 ShotKick { get; private set; }

		public Vector2 Accumulated { get; private set; }

		public int ShotIndex { get; private set; }

		[Conditional("DEVELOP")]
		public void SetShot(Vector2 shotKick, int shotIndex)
		{
		}

		[Conditional("DEVELOP")]
		public void SetSeries(Vector2 accumulated, bool isSeriesActive)
		{
		}
	}
}
