using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class ActivateRiggingCommand : RiggingCommand
	{
		[SerializeField]
		private bool backupActivate;

		[SerializeField]
		public Transform AnimationRoot;

		[SerializeField]
		public Transform SkinnedMeshRoot;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public bool IsActivate { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public ActivateRiggingCommand()
		{
		}

		public ActivateRiggingCommand(bool inIsActivate)
		{
		}
	}
}
