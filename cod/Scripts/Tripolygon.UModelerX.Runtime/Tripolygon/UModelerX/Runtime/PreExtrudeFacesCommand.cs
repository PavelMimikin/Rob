using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class PreExtrudeFacesCommand : UMXCompositeCommand
	{
		public Dictionary<int, int> VertexRemakeMatch;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public bool SelectFaces { get; set; }

		[field: SerializeField]
		public int[] FaceIDs { get; set; }

		protected override void ExecuteCommandsImpl()
		{
		}

		public PreExtrudeFacesCommand(List<int> inFaceIDs, bool bInSelectFaces = true)
		{
		}

		public override void BackupData()
		{
		}
	}
}
