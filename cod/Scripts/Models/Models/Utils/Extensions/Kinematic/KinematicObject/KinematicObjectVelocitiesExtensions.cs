using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.Utils.Extensions.Kinematic.KinematicObject
{
	public static class KinematicObjectVelocitiesExtensions
	{
		public static ValueTuple<Vector3, Vector3> CalculateMoveVelocities([In][IsReadOnly] ref Vector3 prevPosition, [In][IsReadOnly] ref Quaternion prevOrientation, [In][IsReadOnly] ref Vector3 nextPosition, [In][IsReadOnly] ref Quaternion nextOrientation, float dt)
		{
			return default(ValueTuple<Vector3, Vector3>);
		}
	}
}
