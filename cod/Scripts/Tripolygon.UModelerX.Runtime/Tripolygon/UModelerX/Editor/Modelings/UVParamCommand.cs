using System;
using Tripolygon.UModelerX.Runtime;
using UnityEngine;

namespace Tripolygon.UModelerX.Editor.Modelings
{
	[Serializable]
	public abstract class UVParamCommand : ExtraPoolCommand<EdFaceUVParamPool, EdFaceUVParam>
	{
		[SerializeField]
		public int[] FaceIDs;

		protected override int[] KeyIDs
		{
			get
			{
				return null;
			}
		}

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		public override void BackupData()
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		protected new void UpdateHint()
		{
		}
	}
}
