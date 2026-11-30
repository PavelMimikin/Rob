using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class RadialArrayVerticesCommand : UMXCompositeCommand
	{
		private bool rotationConstraints;

		private Vector3 targetCenter;

		private Vector3 rotationCenter;

		private List<Quaternion> rotations;

		private Dictionary<int, int> arrayVertexIDDictionary;

		[field: SerializeField]
		public bool SelectVertices { get; set; }

		[field: SerializeField]
		public int[] VertexIDs { get; set; }

		[field: SerializeField]
		public List<int> ArrayVertexIDs { get; private set; }

		public RadialArrayVerticesCommand()
		{
		}

		public RadialArrayVerticesCommand(List<int> inVertexIDs, Vector3 targetCenter, Vector3 rotationCenter, List<Quaternion> rotations, bool rotationConstraints, bool bInSelectVertices = true)
		{
		}

		protected override void ExecuteCommandsImpl()
		{
		}

		private int ArrayVertex(int vertexID, Quaternion rotation)
		{
			return 0;
		}
	}
}
