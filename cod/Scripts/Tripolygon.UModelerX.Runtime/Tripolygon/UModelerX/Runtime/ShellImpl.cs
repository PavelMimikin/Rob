using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class ShellImpl
	{
		internal static EdMesh Shell(EdMesh inEdMesh, ShellModifierCache shellCache, bool bTopologyChanged, float outerAmount, float innerAmount, int segments, bool evenThickness = false)
		{
			return null;
		}

		private static float CalcEvenThicknessScale(EdMesh edMesh, int vertexID, Vector3 vertexNormal)
		{
			return 0f;
		}

		internal static void CreateBorderFace(EdMesh outEdMesh, int segments, EdFaceHelper parentFace, int[] borderVertex0, int[] borderVertex1, int[] borderUV0 = null, int[] borderUV1 = null)
		{
		}
	}
}
