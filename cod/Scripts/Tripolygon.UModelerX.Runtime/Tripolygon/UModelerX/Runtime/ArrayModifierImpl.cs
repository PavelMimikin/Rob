using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	internal class ArrayModifierImpl
	{
		public static EdMesh LinearArray(EdMesh inEdMesh, EdMesh outEdMesh, LinearArrayModifier.Properties properties)
		{
			return null;
		}

		public static EdMesh RadialArray(EdMesh inEdMesh, EdMesh outEdMesh, Transform tm, RadialArrayModifier.Properties properties)
		{
			return null;
		}

		private static List<float> CalculateLinearOffset(LinearArrayModifier.Properties properties)
		{
			return null;
		}

		private static void CalculateRadialOffset(RadialArrayModifier.Properties properties, Transform tm, out List<Quaternion> rotations)
		{
			rotations = null;
		}

		private static void RotateVectorByDegree(Vector3 vector, Vector3 axis, float degrees, out Vector3 rotatedVector, out Quaternion rotation)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			rotatedVector = default(Vector3);
			rotation = default(Quaternion);
		}

		private static Vector3 GetRotatedPosition(Vector3 pos, Vector3 cor, Quaternion rot, bool rotationConstraints)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}
