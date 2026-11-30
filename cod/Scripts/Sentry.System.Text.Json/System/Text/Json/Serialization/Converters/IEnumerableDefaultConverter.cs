using System.Collections.Generic;

namespace System.Text.Json.Serialization.Converters
{
	internal abstract class IEnumerableDefaultConverter<TCollection, TElement> : JsonCollectionConverter<TCollection, TElement> where TCollection : IEnumerable<TElement>
	{
		internal override bool CanHaveMetadata
		{
			get
			{
				return false;
			}
		}

		protected override bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}
	}
}
