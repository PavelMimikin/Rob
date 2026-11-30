using UnityEngine;

namespace Game.Global.UI
{
	public static class MarkersRules
	{
		public static readonly Vector2 CenterNormalizedPoint;

		private const float HalfViewport = 0.5f;

		private const float CircleRadius = 0.18f;

		private const float CircleRadiusSqr = 0.0324f;

		private const float EllipseRadiusCoefX = 0.75f;

		private const float EllipseRadiusCoefY = 0.75f;

		private const float EllipseRadiusY = 0.375f;

		private const float EllipseRadiusX = 0.375f;

		private const float AngleOffset = 180f;

		private const float BorderOffset = 100f;

		public static Vector2 GetViewportPositionByBounds(Camera camera, Vector3 viewWorldPosition, Vector2 boundsMin, Vector2 boundsMax, out bool inScreen)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			inScreen = default(bool);
			return default(Vector2);
		}

		public static Vector2 ConvertNormalizedPosition(Vector2 normalizedPosition, Rect fromRect, Rect toRect)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private static Vector2 GetViewPortNormalizedByBounds(Vector3 viewPortNormalizedPosition, Vector2 boundsMin, Vector2 boundsMax, out bool inScreen)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			inScreen = default(bool);
			return default(Vector2);
		}

		public static Vector2 ClampViewportByRectangle(Vector2 viewportPosition, Vector2 leftDown, Vector2 rightUp, out bool inRectangle)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			inRectangle = default(bool);
			return default(Vector2);
		}

		public static Vector2 GetOffsetRatio(RectTransform canvas)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static void GetBoundsByRatio(Vector2 ratio, out Vector2 boundMin, out Vector2 boundMax)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			boundMin = default(Vector2);
			boundMax = default(Vector2);
		}

		public static Vector2 GetEllipseBorderPosition(Vector2 parentNormalizedPosition, bool isTargetBehindCamera, out bool insideEllipse, out float angle, bool alwaysOnEllipse = false)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			insideEllipse = default(bool);
			angle = default(float);
			return default(Vector2);
		}

		public static Vector2 GetEllipseBorderPositionByWorldDirection(Vector3 cameraWorldForward, Vector3 targetWorldDirection, Vector2 parentNormalizedPosition, bool isTargetBehindCamera, out bool insideEllipse, out float angle, bool alwaysOnEllipse = false)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			insideEllipse = default(bool);
			angle = default(float);
			return default(Vector2);
		}

		public static Vector2 GetCircleBorderPosition(RectTransform rectTransform, Vector2 parentNormalizedPosition, bool isTargetBehindCamera, out bool insideCircle, out float angle, bool alwaysOnCircle = false)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			insideCircle = default(bool);
			angle = default(float);
			return default(Vector2);
		}

		public static Vector2 GetCircleBorderPositionByWorldDirection(RectTransform rectTransform, Vector3 cameraWorldForward, Vector3 targetWorldDirection, Vector2 parentNormalizedPosition, bool isTargetBehindCamera, out bool insideCircle, out float angle, bool alwaysOnCircle = false)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			insideCircle = default(bool);
			angle = default(float);
			return default(Vector2);
		}

		public static float GetAngle(Vector2 originViewportPosition, Vector3 targetViewportPosition, float baseAngle)
		{
			return 0f;
		}
	}
}
