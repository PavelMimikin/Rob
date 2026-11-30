using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class KillVerticesCommand : UMXCompositeCommand
	{
		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int[] VertexIDs { get; set; }

		protected override void ExecuteCommandsImpl()
		{
		}

		public KillVerticesCommand()
		{
		}

		public KillVerticesCommand(List<int> inVertexIDs)
		{
		}

		public override void BackupData()
		{
		}
	}
}
