using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.QuadTree
{
	[PreferBinarySerialization]
	public class WaterQuadTreeData : ScriptableObject
	{
		public int[] RootNodeIds;

		public WaterQuadTreeNode[] Nodes;
	}
}
