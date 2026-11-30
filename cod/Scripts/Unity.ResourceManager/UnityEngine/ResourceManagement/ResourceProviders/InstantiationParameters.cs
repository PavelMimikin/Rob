namespace UnityEngine.ResourceManagement.ResourceProviders
{
	public struct InstantiationParameters
	{
		private Vector3 m_Position;

		private Quaternion m_Rotation;

		private Transform m_Parent;

		private bool m_InstantiateInWorldPosition;

		private bool m_SetPositionRotation;

		public Vector3 Position
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public Quaternion Rotation
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Quaternion);
			}
		}

		public Transform Parent
		{
			get
			{
				return null;
			}
		}

		public bool InstantiateInWorldPosition
		{
			get
			{
				return false;
			}
		}

		public bool SetPositionRotation
		{
			get
			{
				return false;
			}
		}

		public InstantiationParameters(Transform parent, bool instantiateInWorldSpace)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			m_Position = default(Vector3);
			m_Rotation = default(Quaternion);
			m_Parent = null;
			m_InstantiateInWorldPosition = false;
			m_SetPositionRotation = false;
		}

		public InstantiationParameters(Vector3 position, Quaternion rotation, Transform parent)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			m_Position = default(Vector3);
			m_Rotation = default(Quaternion);
			m_Parent = null;
			m_InstantiateInWorldPosition = false;
			m_SetPositionRotation = false;
		}

		public TObject Instantiate<TObject>(TObject source) where TObject : Object
		{
			return default(TObject);
		}
	}
}
