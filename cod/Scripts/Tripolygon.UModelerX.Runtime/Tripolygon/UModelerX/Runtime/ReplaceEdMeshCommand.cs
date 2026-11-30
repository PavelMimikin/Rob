using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class ReplaceEdMeshCommand : UMXModelerCommandBase
	{
		[SerializeField]
		private EdMesh oldEdMesh;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public EdMesh NewEdMesh { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public ReplaceEdMeshCommand()
		{
		}

		public ReplaceEdMeshCommand(EdMesh inNewEdMesh)
		{
		}
	}
}
