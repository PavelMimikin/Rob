using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Obsolete]
	public class AddBindBoneCommand : RiggingCommand
	{
		public List<int> indexModifier;

		public int bindBoneIndex;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public Transform BoneTransform { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public AddBindBoneCommand()
		{
		}

		public AddBindBoneCommand(Transform inBoneTransform)
		{
		}
	}
}
