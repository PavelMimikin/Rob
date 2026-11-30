using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class RenderableElemIDs
	{
		[SerializeField]
		public readonly List<int> vertexIDs;

		[SerializeField]
		public readonly List<int> edgeIDs;

		[SerializeField]
		public readonly List<int> faceIDs;

		[SerializeField]
		public readonly List<int> softVertexIDs;

		[SerializeField]
		public readonly List<float> softVertexWeights;

		public RenderableElemIDs()
		{
		}

		public RenderableElemIDs(IEnumerable<int> inVertexIDs, IEnumerable<int> inEdgeIDs, IEnumerable<int> inFaceIDs, IEnumerable<int> inSoftVertexIDs = null, IEnumerable<float> inSoftVertexWeights = null)
		{
		}

		public void Empty()
		{
		}
	}
}
