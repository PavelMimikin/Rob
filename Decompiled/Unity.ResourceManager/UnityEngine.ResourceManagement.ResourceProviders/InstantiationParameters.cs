namespace UnityEngine.ResourceManagement.ResourceProviders;

public struct InstantiationParameters
{
	private Vector3 m_Position = default;

	private Quaternion m_Rotation = default;

	private Transform m_Parent = null;

	private bool m_InstantiateInWorldPosition = false;

	private bool m_SetPositionRotation = false;

	public Vector3 Position
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public Quaternion Rotation
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public Transform Parent => null;

	public bool InstantiateInWorldPosition => false;

	public bool SetPositionRotation => false;

	public InstantiationParameters(Transform parent, bool instantiateInWorldSpace)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}

	public InstantiationParameters(Vector3 position, Quaternion rotation, Transform parent)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}

	public TObject Instantiate<TObject>(TObject source) where TObject : Object
	{
		return default;
	}
}
