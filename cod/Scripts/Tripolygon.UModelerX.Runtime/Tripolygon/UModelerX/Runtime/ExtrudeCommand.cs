using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class ExtrudeCommand : DetachCommand
	{
		public List<int> KillVertices;

		public HashSet<int> KillOnlyEdges;

		[field: SerializeField]
		public List<int> OriginalOuterEdgeVertexIDs { get; set; }

		public List<int> OriginalOuterEdgeUVIDs { get; set; }

		public List<int> OriginalInnerLoopEdgeVertexIDs { get; set; }

		public List<int> OriginalInnerLoopEdgeUVIDs { get; set; }

		public List<int> OriginalOuterEdgeFaceIDs { get; set; }

		public List<int> OriginalInnerLoopEdgeFaceIDs { get; set; }

		protected override void InitailizeShelf()
		{
		}

		protected override void KillElement()
		{
		}

		protected override void CreateElement()
		{
		}
	}
}
