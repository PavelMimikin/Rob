using System;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters
{
	internal static class CollectionHelpers<TCollection, TEqualityComparer> where TCollection : new()
	{
		private static Func<int, TEqualityComparer, TCollection> collectionCreator;

		static CollectionHelpers()
		{
		}

		internal static TCollection CreateHashCollection(int count, TEqualityComparer equalityComparer)
		{
			return default(TCollection);
		}
	}
}
