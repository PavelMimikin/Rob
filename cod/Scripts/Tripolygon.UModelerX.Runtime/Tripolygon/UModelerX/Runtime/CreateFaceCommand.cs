using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CreateFaceCommand : UMXModelerCommandBase
	{
		[Serializable]
		public class UVChannelData
		{
			public int Channel;

			public int[] UVIDs;
		}

		[SerializeField]
		private int newFaceID;

		[SerializeField]
		private bool isNGon;

		[SerializeField]
		private List<int> newLoopIDs;

		[SerializeField]
		private List<int> newEdgeIDs;

		[SerializeField]
		private List<int> reviveEdgeIDs;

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
		public int[] VertexIDs { get; set; }

		[field: SerializeField]
		public int[] UVIDs { get; set; }

		[field: SerializeField]
		public List<UVChannelData> AdditionalChannelUVIDs { get; set; }

		[field: SerializeField]
		public int ReservedFaceID { get; set; }

		[field: SerializeField]
		public int[] ReservedEdgeIDs { get; set; }

		[field: SerializeField]
		public PlaneEx HintPlane { get; set; }

		[field: SerializeField]
		public bool ContainsHintPlane { get; set; }

		[field: SerializeField]
		public int NewFaceID { get; private set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public CreateFaceCommand()
		{
		}

		public CreateFaceCommand(List<int> inVertexIDs)
		{
		}

		public CreateFaceCommand(List<int> inVertexIDs, List<int> inUVIDs)
		{
		}

		public CreateFaceCommand(List<int> inVertexIDs, int inReservedFaceID, List<int> inReservedEdgeIDs)
		{
		}

		public CreateFaceCommand(List<int> inVertexIDs, int inReservedFaceID, List<int> inReservedEdgeIDs, PlaneEx inHintPlane)
		{
		}

		public void SetNGon()
		{
		}

		public override void BackupData()
		{
		}
	}
}
