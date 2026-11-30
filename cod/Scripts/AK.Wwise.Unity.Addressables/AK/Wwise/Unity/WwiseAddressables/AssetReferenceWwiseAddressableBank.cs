using System;
using UnityEngine.AddressableAssets;

namespace AK.Wwise.Unity.WwiseAddressables
{
	[Serializable]
	public class AssetReferenceWwiseAddressableBank : AssetReferenceT<WwiseAddressableSoundBank>
	{
		public AssetReferenceWwiseAddressableBank(string guid)
			: base((string)null)
		{
		}
	}
}
