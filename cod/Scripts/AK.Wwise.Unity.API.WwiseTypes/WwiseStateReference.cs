using UnityEngine;

public class WwiseStateReference : WwiseGroupValueObjectReference
{
	[AkShowOnly]
	[SerializeField]
	private WwiseStateGroupReference WwiseStateGroupReference;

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
