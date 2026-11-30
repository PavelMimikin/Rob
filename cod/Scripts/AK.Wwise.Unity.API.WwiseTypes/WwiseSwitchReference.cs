using UnityEngine;

public class WwiseSwitchReference : WwiseGroupValueObjectReference
{
	[AkShowOnly]
	[SerializeField]
	private WwiseSwitchGroupReference WwiseSwitchGroupReference;

	public override WwiseObjectType WwiseObjectType
	{
		get
		{
			return WwiseObjectType.None;
		}
	}

	public override WwiseObjectReference GroupObjectReference
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override WwiseObjectType GroupWwiseObjectType
	{
		get
		{
			return WwiseObjectType.None;
		}
	}
}
