using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class RiggingBoneBackup
	{
		[SerializeField]
		public bool isSelected;

		[SerializeField]
		public Matrix4x4 matrix;

		[SerializeField]
		public Transform transform;

		[SerializeField]
		public int depth;

		[SerializeField]
		public int parentIndex;

		[SerializeField]
		public List<int> childrenIndices;
	}
}
