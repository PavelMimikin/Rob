using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CreateFacesCommand : UMXModelerCommandBase
	{
		[Serializable]
		private class CmdFace
		{
			[SerializeField]
			public int newFaceID;

			[SerializeField]
			public List<int> newLoopIDs;

			[SerializeField]
			public List<int> newEdgeIDs;

			[SerializeField]
			public int[] faceAllEdgeIDs;
		}

		[Serializable]
		internal struct CmdRawFace
		{
			public int[] vertexIDs;
		}

		[SerializeField]
		private CmdFace[] newFaces;

		[SerializeField]
		private CmdRawFace[] rawFaces;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		internal CmdRawFace[] RawFaces
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public int[] NewFaceIDs { get; private set; }

		protected override EdMesh GetEdMesh()
		{
			return null;
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public CreateFacesCommand()
		{
		}

		public CreateFacesCommand(List<List<int>> inVertexIDsArray)
		{
		}

		public CreateFacesCommand(List<int>[] inVertexIDsArray)
		{
		}

		public override void BackupData()
		{
		}
	}
}
