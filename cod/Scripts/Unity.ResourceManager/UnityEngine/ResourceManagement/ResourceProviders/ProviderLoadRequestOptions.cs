using System;
using System.Collections.Generic;
using UnityEngine.ResourceManagement.Util;

namespace UnityEngine.ResourceManagement.ResourceProviders
{
	[Serializable]
	public class ProviderLoadRequestOptions
	{
		public class SerializationAdatapter : BinaryStorageBuffer.ISerializationAdapter<ProviderLoadRequestOptions>, BinaryStorageBuffer.ISerializationAdapter
		{
			private struct Data
			{
				public bool ignoreFailures;

				public int requestTimeout;

				public uint localCachePathOffset;
			}

			IEnumerable<BinaryStorageBuffer.ISerializationAdapter> BinaryStorageBuffer.ISerializationAdapter.Dependencies
			{
				get
				{
					return null;
				}
			}

			object BinaryStorageBuffer.ISerializationAdapter.Deserialize(BinaryStorageBuffer.Reader reader, Type t, uint offset, out uint size)
			{
				size = default(uint);
				return null;
			}

			uint BinaryStorageBuffer.ISerializationAdapter.Serialize(BinaryStorageBuffer.Writer writer, object val)
			{
				return 0u;
			}
		}

		[SerializeField]
		private bool m_IgnoreFailures;

		[SerializeField]
		private int m_WebRequestTimeout;

		[SerializeField]
		private string m_LocalCachePath;

		public bool IgnoreFailures
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int WebRequestTimeout
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public string LocalCachePath
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ProviderLoadRequestOptions Copy()
		{
			return null;
		}
	}
}
