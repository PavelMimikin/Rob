using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class TakeOutVertexCommand : UMXCompositeCommand
	{
		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int VertexID { get; set; }

		[field: SerializeField]
		public List<int> ReviveVertexIDs { get; set; }

		[field: SerializeField]
		public List<int> ReviveNewVertexIDs { get; set; }

		protected override void ExecuteCommandsImpl()
		{
		}

		private void MergeFaceEdges(List<int> faceIDs)
		{
		}

		private void MergeSingleEdges(int edgeID0, int edgeID1)
		{
		}

		public TakeOutVertexCommand()
		{
		}

		public TakeOutVertexCommand(int inVertexID)
		{
		}

		public override void BackupData()
		{
		}
	}
}
