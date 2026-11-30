using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public abstract class MeshTransferCommand : UMXModelerCommandBase
	{
		public enum TransferOption
		{
			NearestFaceCorner = 0
		}

		public enum TransferData
		{
			Normal = 0
		}

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		public abstract EdBuildHint MarkHint { get; }

		protected abstract MeshTransferUtil.TransferLoop transferLoop { get; }

		[field: SerializeField]
		public Mesh Mesh { get; set; }

		[field: SerializeField]
		public Matrix4x4 LocalToWorldMatrix { get; set; }

		[field: SerializeField]
		public bool IsRaycast { get; set; }

		[field: SerializeField]
		public float Range { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}
	}
}
