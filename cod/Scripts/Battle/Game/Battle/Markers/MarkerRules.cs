using Core;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.Map;
using Game.Battle.Markers.Markers3D.Models;
using UnityEngine;

namespace Game.Battle.Markers
{
	public static class MarkerRules
	{
		private static readonly int _layersCollision;

		public static void CreateMapInfoMarker(MapMarkerType mapMarkerType, Vector3 position, Vector3 markerPosition, BattleModel battleModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public static void CreateStaticMapMarker(MapMarkerType mapMarkerType, Vector3 position, BattleModel battleModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public static Marker3DIconModel Create3DMarker(MapMarkerType mapMarkerType, Vector3 position, BattleModel battleModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		public static bool IsVisibleByCamera(BattleCameraModel cameraModel, float maxDistance, Vector3 targetPosition)
		{
			return false;
		}

		public static long GetMinimalShowEndTsForFirstLookMarker(IFirstLookMarkerModel model, MarkerViewDescriptions markerViewDescriptions)
		{
			return 0L;
		}
	}
}
