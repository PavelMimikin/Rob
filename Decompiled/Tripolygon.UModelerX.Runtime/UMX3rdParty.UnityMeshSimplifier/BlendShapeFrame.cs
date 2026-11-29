using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace UMX3rdParty.UnityMeshSimplifier;

[Serializable]
[StructLayout(LayoutKind.Auto)]
public struct BlendShapeFrame(float frameWeight, Vector3[] deltaVertices, Vector3[] deltaNormals, Vector3[] deltaTangents)
{
	public float FrameWeight = 0f;

	public Vector3[] DeltaVertices = null;

	public Vector3[] DeltaNormals = null;

	public Vector3[] DeltaTangents = null;
}
