using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct UMXTRS
	{
		[SerializeField]
		public Vector3 position;

		[SerializeField]
		public Quaternion rotation;

		[SerializeField]
		public Vector3 scale;

		private static Quaternion QuaternionInValid;

		public void GetTransformData(Transform inTransform)
		{
		}

		public void GetTransformData(Matrix4x4 inMatrix)
		{
		}

		public void GetTransformLocalData(Transform inTransform)
		{
		}

		public void SetTransformData(Transform outTransform)
		{
		}

		public void SetTransformLocalData(Transform outTransform)
		{
		}

		public UMXTRS(Transform inTransform)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			position = default(Vector3);
			rotation = default(Quaternion);
			scale = default(Vector3);
		}

		public UMXTRS(Vector3 position, Quaternion rotation, Vector3 scale)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			this.position = default(Vector3);
			this.rotation = default(Quaternion);
			this.scale = default(Vector3);
		}

		public bool IsValid()
		{
			return false;
		}

		public Matrix4x4 GetLocalToWorldMatrix()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Matrix4x4);
		}

		public Matrix4x4 GetWorldToLocalMatrix()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Matrix4x4);
		}
	}
}
