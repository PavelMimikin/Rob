using Core;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.Entities.Grenade.Views;
using UnityEngine;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadePathViewUpdater : IUpdater
	{
		private readonly GrenadePathModel _pathModel;

		private readonly GrenadePathView _view;

		private readonly Vector3[] _pathPoints;

		public GrenadePathViewUpdater(GrenadePathModel pathModel, GrenadeViewDescriptions grenadeViewDescriptions, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private int CalculatePathPointsCount(int pointsCount, int iterations)
		{
			return 0;
		}

		private void UpdateLineRenderer(Vector3[] lineRendererPoints, int count)
		{
		}
	}
}
