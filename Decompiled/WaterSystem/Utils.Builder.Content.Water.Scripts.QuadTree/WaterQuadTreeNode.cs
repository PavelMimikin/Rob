using System;
using Unity.Mathematics;
using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.QuadTree;

[Serializable]
public struct WaterQuadTreeNode(byte deepness, int2 minWorldPosition, int2 maxWorldPosition, int node0 = -1, int node1 = -1, int node2 = -1, int node3 = -1) : IEquatable<WaterQuadTreeNode>
{
	public byte Deepness = 0;

	public int2 MinWorldPosition = default;

	public int2 MaxWorldPosition = default;

	public int Node0 = 0;

	public int Node1 = 0;

	public int Node2 = 0;

	public int Node3 = 0;

	public byte Count = 0;

	public int2 GetCenter()
	{
		return default;
	}

	public int2 GetSize()
	{
		return default;
	}

	public Vector3 GetBoundsCenter()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public Vector3 GetBoundsSize()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public bool DontHaveChildren()
	{
		return false;
	}

	public int GetChildrenNodeId(int index)
	{
		return 0;
	}

	public void AddNodeId(int nodeId)
	{
	}

	public bool Equals(WaterQuadTreeNode other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override readonly int GetHashCode()
	{
		return 0;
	}
}
