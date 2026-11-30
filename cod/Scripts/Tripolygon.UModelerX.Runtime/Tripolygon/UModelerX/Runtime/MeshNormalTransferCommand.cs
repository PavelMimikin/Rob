using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class MeshNormalTransferCommand : MeshTransferCommand
	{
		[SerializeField]
		private EdLoopNormal[] backupLoopNormals;

		[SerializeField]
		private EdLoopNormal[] transLoopNormals;

		private Vector3[] meshCacheNormals;

		private static float angleEpsilon;

		public override EdBuildHint MarkHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		protected override MeshTransferUtil.TransferLoop transferLoop
		{
			get
			{
				return null;
			}
		}

		public MeshNormalTransferCommand(Mesh inMesh, Matrix4x4 inLocalToWorldMatrix, float inRange, bool inIsRaycast)
		{
		}

		public override void BackupData()
		{
		}

		public override void RestoreData()
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		private void TransferNormal(Vector3[] vertices, Vector3[] normals, Vector4[] tangents, Vector2[] uv, Color[] colors, BoneWeight[] boneWeights, int[] indices, Vector3 barycentric, ref EdLoopHelper targetLoop)
		{
		}
	}
}
