using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class PreExtrudeVerticesCommand : UMXCompositeCommand
	{
		[SerializeField]
		public bool SelectVertices;

		[field: SerializeField]
		public int[] VertexIDs { get; set; }

		protected override void ExecuteCommandsImpl()
		{
		}

		public PreExtrudeVerticesCommand()
		{
		}

		public PreExtrudeVerticesCommand(List<int> inVertexIDs, bool bInSelectVertices = true)
		{
		}

		public override void BackupData()
		{
		}
	}
}
