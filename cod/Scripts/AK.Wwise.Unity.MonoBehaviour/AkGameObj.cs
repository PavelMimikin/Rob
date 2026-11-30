using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Wwise/AkGameObj")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
[DefaultExecutionOrder(-25)]
public class AkGameObj : MonoBehaviour
{
	[SerializeField]
	private AkGameObjListenerList m_listeners;

	public bool isEnvironmentAware;

	[SerializeField]
	private bool isStaticObject;

	private Collider m_Collider;

	private AkGameObjEnvironmentData m_envData;

	private AkGameObjPositionData m_posData;

	public bool usePositionOffsetData;

	public AkGameObjPositionOffsetData m_positionOffsetData;

	[SerializeField]
	private float scalingFactor;

	private bool isRegistered;

	[HideInInspector]
	[SerializeField]
	private AkGameObjPosOffsetData m_posOffsetData;

	private const int AK_NUM_LISTENERS = 8;

	[HideInInspector]
	[SerializeField]
	private int listenerMask;

	public float ScalingFactor
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool IsUsingDefaultListeners
	{
		get
		{
			return false;
		}
	}

	public List<AkAudioListener> ListenerList
	{
		get
		{
			return null;
		}
	}

	public bool GameObjIsRegistered()
	{
		return false;
	}

	internal void AddListener(AkAudioListener listener)
	{
	}

	internal void RemoveListener(AkAudioListener listener)
	{
	}

	public AKRESULT Register()
	{
		return AKRESULT.AK_NotImplemented;
	}

	private void UnregisterGameObject()
	{
	}

	public AKRESULT Unregister()
	{
		return AKRESULT.AK_NotImplemented;
	}

	private void SetPosition()
	{
	}

	private void Awake()
	{
	}

	private void RegisterGameObject()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	public virtual Vector3 GetPosition()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default(Vector3);
	}

	public virtual Vector3 GetForward()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default(Vector3);
	}

	public virtual Vector3 GetUpward()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default(Vector3);
	}

	private void OnTriggerEnter(Collider other)
	{
	}

	private void OnTriggerExit(Collider other)
	{
	}
}
