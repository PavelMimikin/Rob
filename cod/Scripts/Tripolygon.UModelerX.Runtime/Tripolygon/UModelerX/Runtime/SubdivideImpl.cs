using System.Collections.Generic;
using UMX3rdParty.OpenSubdiv;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class SubdivideImpl
	{
		public static EdMesh SubdivideDLL(EdMesh inEdMesh, SubdivideModifierCache subdivisionCache, int subdivisionLevel, OpenSubdiv.VtxBoundaryInterpolation interpolation = OpenSubdiv.VtxBoundaryInterpolation.EdgeAndCorner, OpenSubdiv.FVarLinearInterpolation fVarLinearInterpolation = OpenSubdiv.FVarLinearInterpolation.None, bool autoSmoothingGroup = false)
		{
			return null;
		}

		public static EdMesh Subdivide(EdMesh inEdMesh, EdMesh outEdMesh = null)
		{
			return null;
		}

		private static Vector3 AveragePos(List<Vector3> positions)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}
