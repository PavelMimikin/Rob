using System;

namespace AK.Wwise;

[Serializable]
public class State : BaseGroupType
{
	public WwiseStateReference WwiseObjectReference;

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

	public void SetValue()
	{
	}
}
