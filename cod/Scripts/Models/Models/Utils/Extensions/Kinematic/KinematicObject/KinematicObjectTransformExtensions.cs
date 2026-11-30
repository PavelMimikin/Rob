using System;
using System.Numerics;
using Models.References.KinematicObject;

namespace Models.Utils.Extensions.Kinematic.KinematicObject
{
	public static class KinematicObjectTransformExtensions
	{
		public static ValueTuple<Vector3, Quaternion> CalculateTransformFromMovementByNormalizedTime(KinematicObjectMovementDescription movement, float normalizedTime)
		{
			return default(ValueTuple<Vector3, Quaternion>);
		}

		public static Vector3 CalculatePositionFromMovementByNormalizedTime(KinematicObjectMovementDescription movement, float normalizedTime)
		{
			return default(Vector3);
		}

		public static Quaternion CalculateOrientationFromMovementByNormalizedTime(KinematicObjectMovementDescription movement, float normalizedTime)
		{
			return default(Quaternion);
		}
	}
}
