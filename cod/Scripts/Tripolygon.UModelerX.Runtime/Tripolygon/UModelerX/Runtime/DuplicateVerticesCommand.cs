using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class DuplicateVerticesCommand : UMXCompositeCommand
	{
		[field: SerializeField]
		public bool SelectVertices { get; set; }

		[field: SerializeField]
		public int[] VertexIDs { get; set; }

		[field: SerializeField]
		public List<int> DuplicatedVertexIDs { get; private set; }

		[field: SerializeField]
		public Dictionary<int, int> DictFromNewVertexIDToOriginalVertexID { get; private set; }

		protected override void ExecuteCommandsImpl()
		{
		}

		public DuplicateVerticesCommand()
		{
		}

		public DuplicateVerticesCommand(List<int> inVertexIDs, bool bInSelectVertices = true)
		{
		}
	}
}
