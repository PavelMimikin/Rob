using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class LinearArrayVerticesCommand : UMXCompositeCommand
	{
		private List<Vector3> offsets;

		private Dictionary<int, int> arrayVertexIDDictionary;

		[field: SerializeField]
		public bool SelectVertices { get; set; }

		[field: SerializeField]
		public int[] VertexIDs { get; set; }

		[field: SerializeField]
		public List<int> ArrayVertexIDs { get; private set; }

		public LinearArrayVerticesCommand()
		{
		}

		public LinearArrayVerticesCommand(List<int> inFaceIDs, List<Vector3> offsets, bool bInSelectVertices = true)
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
