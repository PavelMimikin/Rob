using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct EdFaceTriangulationHint
	{
		[SerializeField]
		public int faceID;

		[SerializeField]
		public List<TriangulationHint> triangulationHints;

		internal void ApplyOffset(EdElemDeadOffsetBuffers offsetBuffers)
		{
		}
	}
}
