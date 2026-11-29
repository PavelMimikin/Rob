using System;
using UnityEngine;

namespace AK.Wwise;

[Serializable]
public class Switch : BaseGroupType
{
	public WwiseSwitchReference WwiseObjectReference;

	public override WwiseObjectReference ObjectReference
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override WwiseObjectType WwiseObjectType => WwiseObjectType.None;

	public override WwiseObjectType WwiseObjectGroupType => WwiseObjectType.None;

	public void SetValue(GameObject gameObject)
	{
	}
}
