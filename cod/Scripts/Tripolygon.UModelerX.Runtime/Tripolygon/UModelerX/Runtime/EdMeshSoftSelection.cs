using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdMeshSoftSelection
	{
		public struct Result
		{
			public int id;

			public float distance;
		}

		private static EdMeshSoftSelection softSelection;

		private ComputeShader shader;

		private ComputeBuffer vertexBuffer;

		private ComputeBuffer selectVertexIDsBuffer;

		private ComputeBuffer resultBuffer;

		private ComputeBuffer resultCountBuffer;

		private int _kernel;

		private int dispatchCount;

		private static int maxGroupCount;

		public static EdMeshSoftSelection Current
		{
			get
			{
				return null;
			}
		}

		public void Setup(Vector3[] vertex, int[] selectVertexIDs)
		{
		}

		public void Pick(Dictionary<int, float> softSelectionWeightVertexIDs, AnimationCurve softSelectionCurve, float selectionRange)
		{
		}

		public void Dispose()
		{
		}
	}
}
