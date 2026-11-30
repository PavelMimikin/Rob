using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class LinearArrayEdgesCommand : UMXCompositeCommand
	{
		private List<Vector3> offsets;

		private Dictionary<int, int> arrayVertexIDDictionary;

		[field: SerializeField]
		public bool SelectEdges { get; set; }

		[field: SerializeField]
		public int[] EdgeIDs { get; set; }

		[field: SerializeField]
		public List<int> ArrayEdgeIDs { get; private set; }

		public LinearArrayEdgesCommand()
		{
		}

		public LinearArrayEdgesCommand(List<int> inFaceIDs, List<Vector3> offsets, bool bInSelectEdges = true)
		{
		}

		protected override void ExecuteCommandsImpl()
		{
		}

		private int ArrayVertex(int vertexID, Vector3 offset)
		{
			return 0;
		}
	}
}
