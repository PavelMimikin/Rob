using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class RiggingRootChangeCommand : RiggingCommand
	{
		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public Transform ModelTransform { get; set; }

		[field: SerializeField]
		public Transform RootBone { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		public RiggingRootChangeCommand()
		{
		}

		public RiggingRootChangeCommand(Transform inModelTransform, Transform inRootBone)
		{
		}
	}
}
