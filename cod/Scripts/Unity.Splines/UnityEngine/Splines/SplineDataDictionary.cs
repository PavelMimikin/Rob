using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine.Splines
{
	[Serializable]
	internal class SplineDataDictionary<T> : IEnumerable<SplineDataKeyValuePair<T>>, IEnumerable
	{
		[SerializeField]
		private List<SplineDataKeyValuePair<T>> m_Data;

		public IEnumerable<string> Keys
		{
			get
			{
				return null;
			}
		}

		public IEnumerable<SplineData<T>> Values
		{
			get
			{
				return null;
			}
		}

		public SplineData<T> this[string key]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private int FindIndex(string key)
		{
			return 0;
		}

		public bool TryGetValue(string key, out SplineData<T> value)
		{
			value = null;
			return false;
		}

		public SplineData<T> GetOrCreate(string key)
		{
			return null;
		}

		public bool Contains(string key)
		{
			return false;
		}

		public IEnumerator<SplineDataKeyValuePair<T>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public bool Remove(string key)
		{
			return false;
		}

		public void RemoveEmpty()
		{
		}
	}
}
