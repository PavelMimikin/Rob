using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVFaceCommand : UVEditorCommand
	{
		[SerializeField]
		internal bool[] RestoreUnwrappeds;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int[] FaceIDs { get; set; }

		[field: SerializeField]
		public bool Unwrapped { get; set; }

		[field: SerializeField]
		public int UVChannel { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public UVFaceCommand()
		{
		}

		public UVFaceCommand(IEnumerable<int> inFaceIDs, bool inUnwrapped)
		{
		}
	}
}
