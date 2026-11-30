using System;
using System.Collections.Generic;

namespace AK.Wwise.Unity.WwiseAddressables
{
	[Serializable]
	public class StreamingMediaList
	{
		public List<AssetReferenceStreamingMedia> media;

		public AssetReferenceStreamingMedia this[int key]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public void Add(AssetReferenceStreamingMedia m)
		{
		}
	}
}
