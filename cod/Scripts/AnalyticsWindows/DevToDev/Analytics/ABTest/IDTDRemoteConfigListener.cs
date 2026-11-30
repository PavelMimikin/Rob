using System.Collections.Generic;

namespace DevToDev.Analytics.ABTest
{
	public interface IDTDRemoteConfigListener
	{
		void OnChanged(Dictionary<string, DTDRemoteConfigSource> updatedKeys);
	}
}
