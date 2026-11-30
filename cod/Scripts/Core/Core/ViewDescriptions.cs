using System.Collections;
using System.Collections.Generic;
using Framework.Core.Identified;
using UnityEngine;

namespace Core
{
	public abstract class ViewDescriptions<TKey, TValue> : ScriptableObject, ISerializationCallbackReceiver, IEnumerable<TValue>, IEnumerable where TKey : IIdentified where TValue : IIdentified
	{
		protected readonly Dictionary<string, TValue> _dictionary;

		public List<TValue> List { get; private set; }

		public TValue this[TKey description]
		{
			get
			{
				return default(TValue);
			}
		}

		public TValue this[string id]
		{
			get
			{
				return default(TValue);
			}
		}

		protected int Count
		{
			get
			{
				return 0;
			}
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		protected virtual void AfterDeserialize()
		{
		}

		public bool Contains(TKey description)
		{
			return false;
		}

		public IEnumerator<TValue> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
