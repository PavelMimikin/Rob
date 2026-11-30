using Framework.Core.Now;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.Markers.Components;
using Game.Battle.Markers.Views;
using Models.Models.BattleCharacter;

namespace Game.Battle.Markers.Markers3D
{
	public static class Markers3DUtils
	{
		private const float _alphaAnimationSpeed = 1.5f;

		public static bool IsInVisibleDistance(BattleCharacterModel serverPlayer, PositionComponent position, Marker3DViewDescription viewDescription)
		{
			return false;
		}

		public static bool IsInVisibleDistance(BattleCharacterModel serverPlayer, PositionComponent position, float distanceSqr)
		{
			return false;
		}

		public static bool IsHovered(BattleCameraModel cameraModel, TargetColliderComponent targetCollider)
		{
			return false;
		}

		public static void UpdateTransform(BattleCameraModel cameraModel, PositionComponent position, MarkerTransformView transformView, Marker3DViewDescription viewDescription)
		{
		}

		public static void UpdateTimer(INow now, TimerComponent timer, MarkerTimerView timerView)
		{
		}

		public static void UpdateProgressSteps(INow now, ProgressStepsComponent progress, MarkerProgressView progressView, MarkerTextView progressTextView)
		{
		}

		public static void UpdateAlpha(bool isVisible, MarkerAlphaView alphaView)
		{
		}
	}
}
