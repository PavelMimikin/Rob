using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class RiggingSetSkinnedMeshRendererRootCommand : RiggingCommand
	{
		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public Transform RiggingSetSkinnedMeshRendererRoot { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		public RiggingSetSkinnedMeshRendererRootCommand()
		{
		}

		public RiggingSetSkinnedMeshRendererRootCommand(Transform inRiggingSetSkinnedMeshRendererRoot)
		{
		}
	}
}
