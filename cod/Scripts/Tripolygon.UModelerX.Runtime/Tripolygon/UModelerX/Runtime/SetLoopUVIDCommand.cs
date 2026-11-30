using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class SetLoopUVIDCommand : UVEditorCommand
	{
		[SerializeField]
		internal int[] RestoreUVIDs;

		[SerializeField]
		public int UVChannel;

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
		public int FaceHoleID { get; set; }

		[field: SerializeField]
		public int[] LoopIDs { get; set; }

		[field: SerializeField]
		public int[] UVIDs { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public SetLoopUVIDCommand()
		{
		}

		public SetLoopUVIDCommand(int uvChannel, int inFaceID, int inFaceHoleID, IEnumerable<int> inUVIDs)
		{
		}

		public SetLoopUVIDCommand(int uvChannel, IEnumerable<int> inLoopIDs, int inUVID)
		{
		}

		public SetLoopUVIDCommand(int uvChannel, IEnumerable<int> inLoopIDs, IEnumerable<int> inUVIDs)
		{
		}
	}
}
