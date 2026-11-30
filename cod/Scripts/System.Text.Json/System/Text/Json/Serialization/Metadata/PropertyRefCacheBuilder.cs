using System.Collections.Generic;

namespace System.Text.Json.Serialization.Metadata
{
	internal sealed class PropertyRefCacheBuilder
	{
		private readonly List<PropertyRef> _propertyRefs;

		private readonly HashSet<PropertyRef> _added;

		public readonly PropertyRef[] OriginalCache;

		public int TotalCount
		{
			get
			{
				return 0;
			}
		}

		public PropertyRefCacheBuilder(PropertyRef[] originalCache)
		{
		}

		public PropertyRef[] ToArray()
		{
			return null;
		}

		public void TryAdd(PropertyRef propertyRef)
		{
		}
	}
}
