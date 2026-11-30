using Tripolygon.UModelerX.Runtime;
using UnityEngine;

namespace Tripolygon.UModelerX.Editor.Modelings
{
	public class SetCustomNormalCommand : CustomNormalCommand
	{
		[SerializeField]
		public Vector3 FaceNormal;

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		private void InitailizeNormalLoops()
		{
		}

		public void UpdateCustomNormalRotation(Vector3 faceNormal, Quaternion normalRotation)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}
	}
}
