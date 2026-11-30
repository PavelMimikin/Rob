using System;
using System.Collections.Generic;

namespace AK.Wwise.Unity.WwiseAddressables
{
	[Serializable]
	public class WwiseBankPerPlatformEntry
	{
		public string WwisePlatform;

		[NonSerialized]
		public Dictionary<string, AssetReferenceWwiseBankData> LocalizedBanks;

		[NonSerialized]
		public Dictionary<string, StreamingMediaList> LocalizedStreamingMedia;

		public string[] LocalizedBankKeys;

		public AssetReferenceWwiseBankData[] LocalizedBanksValues;

		public string[] LocalizedStreamingMediaKeys;

		public LocalizedStreamingMediaList LocalizedStreamingMediaValues;

		public void Deserialize()
		{
		}
	}
}
