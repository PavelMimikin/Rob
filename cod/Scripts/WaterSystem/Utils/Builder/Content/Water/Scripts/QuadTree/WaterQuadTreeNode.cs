using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.QuadTree
{
	[Serializable]
	public struct WaterQuadTreeNode : IEquatable<WaterQuadTreeNode>
	{
		public byte Deepness;

		public int2 MinWorldPosition;

		public int2 MaxWorldPosition;

		public int Node0;

		public int Node1;

		public int Node2;

		public int Node3;

		public byte Count;

		public WaterQuadTreeNode(byte deepness, int2 minWorldPosition, int2 maxWorldPosition, int node0 = -1, int node1 = -1, int node2 = -1, int node3 = -1)
		{
			Deepness = 0;
			MinWorldPosition = default(int2);
			MaxWorldPosition = default(int2);
			Node0 = 0;
			Node1 = 0;
			Node2 = 0;
			Node3 = 0;
			Count = 0;
		}

		public int2 GetCenter()
		{
			return default(int2);
		}

		public int2 GetSize()
		{
			return default(int2);
		}

		public Vector3 GetBoundsCenter()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public Vector3 GetBoundsSize()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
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

		[IsReadOnly]
		public override int GetHashCode()
		{
			return 0;
		}
	}
}
