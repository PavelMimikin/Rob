using System;
using System.Runtime.InteropServices;

namespace UMX3rdParty.UnityMeshSimplifier;

[Serializable]
[StructLayout(LayoutKind.Auto)]
public struct BlendShape(string shapeName, BlendShapeFrame[] frames)
{
	public string ShapeName = null;

	public BlendShapeFrame[] Frames = null;
}
