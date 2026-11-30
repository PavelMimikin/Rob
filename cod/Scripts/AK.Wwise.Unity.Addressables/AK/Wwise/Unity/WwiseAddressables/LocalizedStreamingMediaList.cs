using System;
using System.Collections.Generic;

namespace AK.Wwise.Unity.WwiseAddressables
{
	[Serializable]
	public class LocalizedStreamingMediaList
	{
		public List<StreamingMediaList> localizedMediaList;

		public StreamingMediaList this[int key]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public void Add(StreamingMediaList mediaList)
		{
		}

		public void Add(List<StreamingMediaList> mediaList)
		{
		}
	}
}
