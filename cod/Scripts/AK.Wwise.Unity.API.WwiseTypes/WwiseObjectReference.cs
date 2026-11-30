using System;
using UnityEngine;

public abstract class WwiseObjectReference : ScriptableObject
{
	[AkShowOnly]
	[SerializeField]
	private string objectName;

	[AkShowOnly]
	[SerializeField]
	private uint id;

	[AkShowOnly]
	[SerializeField]
	private string guid;

	public Guid Guid
	{
		get
		{
			return default(Guid);
		}
	}

	public string ObjectName
	{
		get
		{
			return null;
		}
	}

	public virtual string DisplayName
	{
		get
		{
			return null;
		}
	}

	public uint Id
	{
		get
		{
			return 0u;
		}
	}

	public abstract WwiseObjectType WwiseObjectType { get; }
}
