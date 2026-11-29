using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Physics.PhysicsBodies;
using Models.Physics.Utils;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug;

public class ShotBlockedDebugModel
{
	public bool IsCalculated { get; private set; }

	public Vector3 ShotPosition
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

	public Vector3 CameraHitPosition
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

	public bool HasCameraHit { get; private set; }

	public PhysicsBodyId CameraHitBodyId { get; private set; }

	public bool HasShotHit { get; private set; }

	public Vector3 ShotHitPosition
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

	public PhysicsBodyId ShotHitBodyId { get; private set; }

	[Conditional("DEVELOP")]
	public void Reset()
	{
	}

	[Conditional("DEVELOP")]
	public void SetAim(Vector3 shotPosition, Vector3 cameraHitPosition, RaycastResult cameraRaycastResult)
	{
	}

	[Conditional("DEVELOP")]
	public void SetShotHit(Vector3 shotHitPosition, PhysicsBodyId shotHitBodyId)
	{
	}
}
