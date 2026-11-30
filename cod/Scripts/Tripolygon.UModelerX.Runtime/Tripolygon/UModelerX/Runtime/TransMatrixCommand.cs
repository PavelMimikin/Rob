using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class TransMatrixCommand : UMXModelerCommandBase
	{
		[SerializeField]
		public Matrix4x4 TranslateMatrix;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		private void TransformEdMesh(Matrix4x4 tm)
		{
		}
	}
}
