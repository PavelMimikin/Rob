using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.Models.ReadOnlyDictionaryModel
{
	public class ReadOnlyDictionaryModel<TDescription, TModel> : IReadOnlyDictionaryModel<TDescription, TModel>, IReadOnlyDictionary<TDescription, TModel>, IEnumerable<KeyValuePair<TDescription, TModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TDescription, TModel>> where TDescription : class, IEnumItem
	{
		protected readonly Dictionary<TDescription, TModel> _models;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public TModel this[TDescription key]
		{
			get
			{
				return default(TModel);
			}
		}

		public IEnumerable<TDescription> Keys
		{
			get
			{
				return null;
			}
		}

		public IEnumerable<TModel> Values
		{
			get
			{
				return null;
			}
		}

		protected ReadOnlyDictionaryModel(ReadOnlyEnum<TDescription> descriptions, Func<TDescription, TModel> build)
		{
		}

		public IEnumerator<KeyValuePair<TDescription, TModel>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public bool ContainsKey(TDescription key)
		{
			return false;
		}

		public bool TryGetValue(TDescription key, out TModel value)
		{
			value = default(TModel);
			return false;
		}
	}
}
