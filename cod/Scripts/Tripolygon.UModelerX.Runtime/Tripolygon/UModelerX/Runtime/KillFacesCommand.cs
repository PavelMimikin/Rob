using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class KillFacesCommand : UMXCompositeCommand
	{
		public bool DeselectAll;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int[] FaceIDs { get; set; }

		protected override void ExecuteCommandsImpl()
		{
		}

		public KillFacesCommand()
		{
		}

		public KillFacesCommand(IEnumerable<int> inFaceIDs, bool bInDeselectAll)
		{
		}
	}
}
