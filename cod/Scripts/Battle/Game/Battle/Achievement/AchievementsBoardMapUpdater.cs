using Core.Updater;
using Game.Global.UI.Map;
using UnityEngine;

namespace Game.Battle.Achievement
{
	public class AchievementsBoardMapUpdater : IUpdater
	{
		private static readonly Vector2 _boardCenter;

		private readonly IUpdater[] _updaters;

		public AchievementsBoardMapUpdater(AchievementsDialogModel dialogModel, MapViewDescription zoomViewDescription, MapView mapView)
		{
		}

		public void Update()
		{
		}

		private static float GetCoverZoom(MapView mapView)
		{
			return 0f;
		}
	}
}
