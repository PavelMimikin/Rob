using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class RadialArrayEdgesCommand : UMXCompositeCommand
	{
		private bool rotationConstraints;

		private Vector3 targetCenter;

		private Vector3 rotationCenter;

		private List<Quaternion> rotations;

		private Dictionary<int, int> arrayVertexIDDictionary;

		[field: SerializeField]
		public bool SelectEdges { get; set; }

		[field: SerializeField]
		public int[] EdgeIDs { get; set; }

		[field: SerializeField]
		public List<int> ArrayEdgeIDs { get; private set; }

		public RadialArrayEdgesCommand()
		{
		}

		public RadialArrayEdgesCommand(List<int> inEdgeIDs, Vector3 targetCenter, Vector3 rotationCenter, List<Quaternion> rotations, bool rotationConstraints, bool bInSelectEdges = true)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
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
