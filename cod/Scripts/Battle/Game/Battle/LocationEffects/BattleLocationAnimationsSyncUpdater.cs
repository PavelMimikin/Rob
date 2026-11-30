using System.Collections.Generic;
using Core.Updater;
using Framework.Core.Now;
using Game.Locations;
using UnityEngine.Splines;
using Utils.TweenAnimation;

namespace Game.Battle.LocationEffects
{
	public class BattleLocationAnimationsSyncUpdater : IUpdater
	{
		private readonly INow _now;

		private readonly List<TweenAnimation> _tweenAnimationsWithServerTime;

		private readonly List<SplineAnimate> _splineAnimationsWithServerTime;

		private bool _isInited;

		public BattleLocationAnimationsSyncUpdater(LocationScreenViewModel locationScreenViewModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
