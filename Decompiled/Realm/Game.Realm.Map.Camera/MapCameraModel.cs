using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Realm.Map.Camera;

public class MapCameraModel
{
	private const float _positionSqrTollerance = 0.01f;

	private const float _distanceTollerance = 0.1f;

	public Vector3 CurrentPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector3 TargetPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool IsDragged { get; set; }

	public bool IsZoomSliderDragged { get; set; }

	public float CurrentDistance { get; private set; }

	public float TargetDistance { get; private set; }

	public float PositionSpeed { get; private set; }

	public float ZoomSpeed { get; private set; }

	public Vector2 TargetDistanceScreenPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float NormalizedZoom { get; private set; }

	public float NormalizedDistance { get; private set; }

	public bool IsCurrentPositionOnTarget => false;

	public bool IsCurrentDistanceOnTarget => false;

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
