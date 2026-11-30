using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class KillUVsCommand : UMXCompositeCommand
	{
		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int[] UVIDs { get; set; }

		protected override void ExecuteCommandsImpl()
		{
		}

		public KillUVsCommand()
		{
		}

		public KillUVsCommand(List<int> inUVIDs)
		{
		}
	}
}
