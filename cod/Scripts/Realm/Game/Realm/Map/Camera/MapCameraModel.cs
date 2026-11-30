using UnityEngine;

namespace Game.Realm.Map.Camera
{
	public class MapCameraModel
	{
		private const float _positionSqrTollerance = 0.01f;

		private const float _distanceTollerance = 0.1f;

		public Vector3 CurrentPosition { get; set; }

		public Vector3 TargetPosition { get; private set; }

		public bool IsDragged { get; set; }

		public bool IsZoomSliderDragged { get; set; }

		public float CurrentDistance { get; private set; }

		public float TargetDistance { get; private set; }

		public float PositionSpeed { get; private set; }

		public float ZoomSpeed { get; private set; }

		public Vector2 TargetDistanceScreenPosition { get; private set; }

		public float NormalizedZoom { get; private set; }

		public float NormalizedDistance { get; private set; }

		public bool IsCurrentPositionOnTarget
		{
			get
			{
				return false;
			}
		}

		public bool IsCurrentDistanceOnTarget
		{
			get
			{
				return false;
			}
		}

		public void SetTargetDistance(float distance, Vector2 targetDistanceScreenPosition, float speed)
		{
		}

		public void SetCurrentDistance(float distance, float normalizedZoom, float normalizedDistance)
		{
		}

		public void SetTargetPosition(Vector3 targetPosition, float speed)
		{
		}
	}
}
