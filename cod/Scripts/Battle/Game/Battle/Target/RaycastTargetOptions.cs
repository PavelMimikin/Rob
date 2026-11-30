using System;
using UnityEngine;

namespace Game.Battle.Target
{
	[Serializable]
	public struct RaycastTargetOptions : IEquatable<RaycastTargetOptions>, ISerializationCallbackReceiver
	{
		[SerializeField]
		public Vector3 FaceDirection;

		[SerializeField]
		[Range(0f, 180f)]
		public float FaceInteractionAngle;

		public float InteractionAngleCos;

		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(RaycastTargetOptions other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(RaycastTargetOptions rto1, RaycastTargetOptions rto2)
		{
			return false;
		}

		public static bool operator !=(RaycastTargetOptions rto1, RaycastTargetOptions rto2)
		{
			return false;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
