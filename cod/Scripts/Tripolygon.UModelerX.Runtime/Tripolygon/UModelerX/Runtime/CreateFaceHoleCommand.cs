using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CreateFaceHoleCommand : UMXModelerCommandBase
	{
		[Serializable]
		public class UVChannelData
		{
			public int Channel;

			public int[] UVIDs;
		}

		[SerializeField]
		private int newFaceHoleID;

		[SerializeField]
		private List<int> newLoopIDs;

		[SerializeField]
		private List<int> newEdgeIDs;

		[SerializeField]
		private int[] faceAllEdgeIDs;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int FaceID { get; set; }

		[field: SerializeField]
		public int ReservedFaceHoleID { get; set; }

		[field: SerializeField]
		public int[] ReservedEdgeIDs { get; set; }

		[field: SerializeField]
		public int[] VertexIDs { get; set; }

		[field: SerializeField]
		public int[] UVIDs { get; set; }

		[field: SerializeField]
		public List<UVChannelData> AdditionalChannelUVIDs { get; set; }

		[field: SerializeField]
		public int NewFaceHoleID { get; private set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public CreateFaceHoleCommand()
		{
		}

		public CreateFaceHoleCommand(int inFaceID, List<int> inVertexIDs)
		{
		}

		public CreateFaceHoleCommand(int inFaceID, List<int> inVertexIDs, int inReservedFaceHoleID, List<int> inReservedEdgeIDs)
		{
		}

		public override void BackupData()
		{
		}
	}
}
