using AK.Wwise.Unity.WwiseAddressables;
using UnityEngine;

public class WwiseBankReference : WwiseObjectReference
{
	[SerializeField]
	[AkShowOnly]
	private WwiseAddressableSoundBank bank;

	public WwiseAddressableSoundBank AddressableBank => null;

	public override WwiseObjectType WwiseObjectType => WwiseObjectType.None;
}
