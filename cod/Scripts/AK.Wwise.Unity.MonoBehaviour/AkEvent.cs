using System;
using System.Collections.Generic;
using AK.Wwise;
using UnityEngine;
using UnityEngine.Serialization;

[AddComponentMenu("Wwise/AkEvent")]
[ExecuteInEditMode]
[RequireComponent(typeof(AkGameObj))]
public class AkEvent : AkDragDropTriggerHandler
{
	public enum LoopMode
	{
		None = 0,
		Loop = 1,
		LoopRandom = 2
	}

	[Serializable]
	public class CallbackData
	{
		public CallbackFlags Flags;

		public string FunctionName;

		public GameObject GameObject;

		public void CallFunction(AkEventCallbackMsg eventCallbackMsg)
		{
		}
	}

	public AkActionOnEventType actionOnEventType;

	public AkCurveInterpolation curveInterpolation;

	[Tooltip("Enables additional options to reuse existing events.  Use it to transform a Play event into a Stop event without having to define one in the Wwise Project.")]
	public bool enableActionOnEvent;

	public Event data;

	private GameObject otherGameObject;

	[Tooltip("Subscribe to Event callbacks with a custom handler.")]
	public bool useCallbacks;

	[Tooltip("Whether to automatically stop the event when the GameObject is disabled.")]
	[FormerlySerializedAs("stopSoundOnDestroy")]
	public bool stopSoundOnDisable;

	public List<CallbackData> Callbacks;

	public GameObject soundEmitterObject;

	public float transitionDuration;

	private AkEventCallbackMsg EventCallbackMsg;

	[HideInInspector]
	[SerializeField]
	[FormerlySerializedAs("eventID")]
	private int eventIdInternal;

	[HideInInspector]
	[SerializeField]
	[FormerlySerializedAs("valueGuid")]
	private byte[] valueGuidInternal;

	[HideInInspector]
	[SerializeField]
	[FormerlySerializedAs("m_callbackData")]
	private AkEventCallbackData m_callbackDataInternal;

	protected override BaseType WwiseType
	{
		get
		{
			return null;
		}
	}

	public uint playingId
	{
		get
		{
			return 0u;
		}
	}

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.2 and will be removed in a future release.")]
	public int eventID
	{
		get
		{
			return 0;
		}
	}

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public byte[] valueGuid
	{
		get
		{
			return null;
		}
	}

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public AkEventCallbackData m_callbackData
	{
		get
		{
			return null;
		}
	}

	[Obsolete("This property will be removed in a future release. Use stopSoundOnDisable instead.")]
	public bool stopSoundOnDestroy
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	private void Callback(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info)
	{
	}

	public override void HandleEvent(GameObject in_gameObject)
	{
	}

	protected void OnDisable()
	{
	}

	public void Stop(int _transitionDuration)
	{
	}

	public void Stop(int _transitionDuration, AkCurveInterpolation _curveInterpolation)
	{
	}
}
