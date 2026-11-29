using System;
using UnityEngine;

namespace Cinemachine;

[DocumentationSorting(DocumentationSortingAttribute.Level.UserRef)]
[AddComponentMenu("Cinemachine/CinemachineSmoothPath")]
[SaveDuringPlay]
[DisallowMultipleComponent]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.cinemachine@2.9/manual/CinemachineSmoothPath.html")]
public class CinemachineSmoothPath : CinemachinePathBase
{
	[Serializable]
	[DocumentationSorting(DocumentationSortingAttribute.Level.UserRef)]
	public struct Waypoint
	{
		[Tooltip("Position in path-local space")]
		public Vector3 position;

		[Tooltip("Defines the roll of the path at this waypoint.  The other orientation axes are inferred from the tangent and world up.")]
		public float roll;

		internal Vector4 AsVector4
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default;
			}
		}

		internal static Waypoint FromVector4(Vector4 v)
		{
			return default;
		}
	}

	[Tooltip("If checked, then the path ends are joined to form a continuous loop.")]
	public bool m_Looped;

	[Tooltip("The waypoints that define the path.  They will be interpolated using a bezier curve.")]
	public Waypoint[] m_Waypoints;

	internal Waypoint[] m_ControlPoints1;

	internal Waypoint[] m_ControlPoints2;

	private bool m_IsLoopedCache;

	public override float MinPos => 0f;

	public override float MaxPos => 0f;

	public override bool Looped => false;

	public override int DistanceCacheSampleStepsPerSegment => 0;

	private void OnValidate()
	{
	}

	private void Reset()
	{
	}

	public override void InvalidateDistanceCache()
	{
	}

	internal void UpdateControlPoints()
	{
	}

	private float GetBoundingIndices(float pos, out int indexA, out int indexB)
	{
		indexA = default;
		indexB = default;
		return 0f;
	}

	public override Vector3 EvaluateLocalPosition(float pos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public override Vector3 EvaluateLocalTangent(float pos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public override Quaternion EvaluateLocalOrientation(float pos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private static Quaternion RollAroundForward(float angle)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}
}
