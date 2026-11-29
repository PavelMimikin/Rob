using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

internal class MirrorImpl
{
	private enum MirrorLoopCondition
	{
		None,
		AllMirror,
		IncidenceMirror,
		ReflectionMirror
	}

	private static PlaneEx mirrorPlane;

	private static MirrorCache cache;

	public static EdMesh Mirror(UModelerXEditableMesh modelerMesh, EdMesh inEdMesh, EdMesh outEdMesh, PlaneEx inMirrorPlane, bool killOriginalFace = false)
	{
		return null;
	}

	private static void RemoveStraitVertex(ref List<int> vertexList, ref List<int> uvList)
	{
	}

	private static Vector3 MirrorPos(Vector3 pos, out float t)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		t = default;
		return default;
	}

	private static Vector3 MirrorRaycast(Vector3 pos, Vector3 target, out float t)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		t = default;
		return default;
	}
}
