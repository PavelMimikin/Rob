using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class TranslateTransformsCommand : UMXModelerCommandBase
	{
		[SerializeField]
		private UMXTRS[] umxBackUpTRS;

		[SerializeField]
		public Transform[] Transforms;

		[SerializeField]
		private UMXTRS[] umxTranslateTRS;

		public override UMXCommandModificationType ModificationType
		{
			get
			{
				return UMXCommandModificationType.None;
			}
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public TranslateTransformsCommand(Transform[] inTransforms)
		{
		}

		public void UpdateTransform(Transform inTransform, Vector3 pos, Quaternion rot)
		{
		}

		private void UpdateTransform()
		{
		}
	}
}
