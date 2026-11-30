using System;
using Unity.Mathematics;
using UnityEngine;

namespace Utils.Constraints.Data
{
	[Serializable]
	public struct ConstraintHierarchyNodeComponentData
	{
		public Transform ParentNode;

		public Transform Node;

		public float3 LocalPosition;

		public quaternion LocalOrientation;
	}
}
