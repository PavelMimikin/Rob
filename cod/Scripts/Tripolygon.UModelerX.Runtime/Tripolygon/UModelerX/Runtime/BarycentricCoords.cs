using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class BarycentricCoords
	{
		public List<Vector3> positions;

		public List<Vector3> barycentricCoords;

		public int[] triangles;

		public int faceID;

		public PlaneEx plane;

		public BarycentricCoords(EdMesh edMesh, int faceID)
		{
		}

		public ValueTuple<Vector3, int> GetBarycentricCoord(Vector3 position, bool nearest = false)
		{
			return default(ValueTuple<Vector3, int>);
		}

		public ValueTuple<Vector3, int> GetBarycentricCoordInRemesh(Vector3 position, bool nearest = false)
		{
			return default(ValueTuple<Vector3, int>);
		}

		public Vector2 GetCalculateBarycentricUV(EdMesh edMesh, Vector3 barycentricCoord, int positionIndex, int uvChannel)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static Vector3 CalculateBarycentric(Vector3 barycentricCoord, Vector3[] vector3Array)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static Vector2 CalculateBarycentric(Vector3 barycentricCoord, Vector2[] vector2Array)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static Vector3 CalculateBarycentric(Vector3 barycentricCoord, Vector3[] vector3Array, int positionOffset)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static ValueTuple<Vector3, int> GetBarycentricCoords(Vector3[] vertices, Vector3 inPoint, bool nearest = false)
		{
			return default(ValueTuple<Vector3, int>);
		}
	}
}
