using System.Collections;
using System.Collections.Generic;
using DevToDev.Core.External.Modules.ABTests;

namespace DevToDev.Analytics.UnityWrapper.Windows
{
	public class DTDRemoteConfigCollection : IEnumerable
	{
		private IDictionary<string, DTDRemoteConfigValue> remoteData;

		private IDictionary<string, DTDRemoteConfigValue> defaultData;

		internal IDictionary<string, DTDRemoteConfigValue> data
		{
			get
			{
				return null;
			}
		}

		public DTDRemoteConfigValue this[string key]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public IEnumerator GetEnumerator()
		{
			return null;
		}

		internal DTDRemoteConfigCollection()
		{
		}

		internal DTDRemoteConfigCollection(IDictionary<string, DTDRemoteConfigValue> data)
		{
		}

		internal void Reset()
		{
		}

		internal void SetDefaultData(IDictionary<string, object> data)
		{
		}

		internal void SetRemoteData(IDictionary<string, RemoteConfigValue> data)
		{
		}

		internal void ResetRemoteData()
		{
		}

		public bool HasKey(string key)
		{
			return false;
		}

		private static DTDRemoteConfigSource ConvertSource(ERemoteConfigSource source)
		{
			return DTDRemoteConfigSource.Undefined;
		}
	}
}
