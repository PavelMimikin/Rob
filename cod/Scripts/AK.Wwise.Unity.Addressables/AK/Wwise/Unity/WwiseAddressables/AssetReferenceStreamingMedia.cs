using System;
using UnityEngine.AddressableAssets;

namespace AK.Wwise.Unity.WwiseAddressables
{
	[Serializable]
	public class AssetReferenceStreamingMedia : AssetReferenceT<WwiseStreamingMediaAsset>
	{
		public string id;

		public AssetReferenceStreamingMedia(string guid, string id)
			: base((string)null)
		{
		}
	}
}
