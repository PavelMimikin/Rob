using AK.Wwise.Unity.WwiseAddressables;
using UnityEngine;

public class WwiseBankReference : WwiseObjectReference
{
	[SerializeField]
	[AkShowOnly]
	private WwiseAddressableSoundBank bank;

	public WwiseAddressableSoundBank AddressableBank
	{
		get
		{
			return null;
		}
	}

	public override WwiseObjectType WwiseObjectType
	{
		get
		{
			return WwiseObjectType.None;
		}
	}
}
