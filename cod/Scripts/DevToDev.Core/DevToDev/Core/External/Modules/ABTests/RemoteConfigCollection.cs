using System.Collections;
using System.Collections.Generic;

namespace DevToDev.Core.External.Modules.ABTests
{
	internal class RemoteConfigCollection : IEnumerable
	{
		private Dictionary<string, RemoteConfigValue> configData;

		public RemoteConfigValue this[string key]
		{
			get
			{
				return null;
			}
		}

		public IEnumerator GetEnumerator()
		{
			return null;
		}

		public RemoteConfigCollection(Dictionary<string, RemoteConfigValue> data)
		{
		}

		public void Reset()
		{
		}
	}
}
