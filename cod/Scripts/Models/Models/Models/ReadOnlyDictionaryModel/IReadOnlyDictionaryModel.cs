using System.Collections;
using System.Collections.Generic;

namespace Models.Models.ReadOnlyDictionaryModel
{
	public interface IReadOnlyDictionaryModel<TDescription, TModel> : IReadOnlyDictionary<TDescription, TModel>, IEnumerable<KeyValuePair<TDescription, TModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TDescription, TModel>>
	{
	}
}
