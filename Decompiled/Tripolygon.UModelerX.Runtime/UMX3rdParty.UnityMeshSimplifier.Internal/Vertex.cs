using System;

namespace UMX3rdParty.UnityMeshSimplifier.Internal;

internal struct Vertex(int index, Vector3d p) : IEquatable<Vertex>
{
	public int index = 0;

	public Vector3d p = default;

	public int tstart = 0;

	public int tcount = 0;

	public SymmetricMatrix q = default;

	public bool borderEdge = false;

	public bool borderCollapsible = false;

	public bool uvSeamEdge = false;

	public bool uvFoldoverEdge = false;

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(Vertex other)
	{
		return false;
	}
}
