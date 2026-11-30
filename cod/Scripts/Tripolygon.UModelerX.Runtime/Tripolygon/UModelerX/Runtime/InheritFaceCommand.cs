using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class InheritFaceCommand : UMXCompositeCommand
	{
		[field: SerializeField]
		public int ParentFaceID { get; set; }

		[field: SerializeField]
		public int NewFaceID { get; set; }

		public InheritFaceOptions Options { get; set; }

		[field: SerializeField]
		private int InheritedMatID { get; set; }

		[field: SerializeField]
		private int InheritedSmoothingGroup { get; set; }

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		public InheritFaceCommand()
		{
		}

		public InheritFaceCommand(int parentFaceID, int newFaceID, InheritFaceOptions options = null)
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void ExecuteCommandsImpl()
		{
		}

		private void ApplyFaceProperties()
		{
		}

		private void InheritFaceColor(EdMesh edMesh)
		{
		}

		private void InheritFaceUVParam(EdMesh edMesh)
		{
		}

		private void InheritFaceTriangulationHint(EdMesh edMesh)
		{
		}
	}
}
