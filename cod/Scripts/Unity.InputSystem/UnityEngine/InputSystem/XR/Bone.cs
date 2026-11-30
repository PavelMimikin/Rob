namespace UnityEngine.InputSystem.XR
{
	public struct Bone
	{
		public uint m_ParentBoneIndex;

		public Vector3 m_Position;

		public Quaternion m_Rotation;

		public uint parentBoneIndex
		{
			get
			{
				return 0u;
			}
			set
			{
			}
		}

		public Vector3 position
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		public Quaternion rotation
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Quaternion);
			}
			set
			{
			}
		}
	}
}
