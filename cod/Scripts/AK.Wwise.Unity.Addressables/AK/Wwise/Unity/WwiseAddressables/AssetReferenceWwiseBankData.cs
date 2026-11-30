using System;
using UnityEngine.AddressableAssets;

namespace AK.Wwise.Unity.WwiseAddressables
{
	[Serializable]
	public class AssetReferenceWwiseBankData : AssetReferenceT<WwiseSoundBankAsset>
	{
		public AssetReferenceWwiseBankData(string guid)
			: base((string)null)
		{
		}
	}
}
