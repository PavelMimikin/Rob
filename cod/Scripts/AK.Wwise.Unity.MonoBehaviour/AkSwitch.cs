using System;
using AK.Wwise;
using UnityEngine;
using UnityEngine.Serialization;

[AddComponentMenu("Wwise/AkSwitch")]
[ExecuteInEditMode]
[DefaultExecutionOrder(-10)]
public class AkSwitch : AkDragDropTriggerHandler
{
	public Switch data;

	[HideInInspector]
	[SerializeField]
	[FormerlySerializedAs("valueID")]
	private int valueIdInternal;

	[HideInInspector]
	[SerializeField]
	[FormerlySerializedAs("groupID")]
	private int groupIdInternal;

	[HideInInspector]
	[SerializeField]
	[FormerlySerializedAs("valueGuid")]
	private byte[] valueGuidInternal;

	[HideInInspector]
	[SerializeField]
	[FormerlySerializedAs("groupGuid")]
	private byte[] groupGuidInternal;

	protected override BaseType WwiseType
	{
		get
		{
			return null;
		}
	}

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public int valueID
	{
		get
		{
			return 0;
		}
	}

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public int groupID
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
	public byte[] groupGuid
	{
		get
		{
			return null;
		}
	}

	protected override void Awake()
	{
	}

	public override void HandleEvent(GameObject in_gameObject)
	{
	}
}
