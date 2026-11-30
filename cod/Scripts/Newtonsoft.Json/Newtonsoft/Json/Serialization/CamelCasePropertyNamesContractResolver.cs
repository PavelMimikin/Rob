using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	[NullableContext(1)]
	[Nullable(0)]
	public class CamelCasePropertyNamesContractResolver : DefaultContractResolver
	{
		private static readonly object TypeContractCacheLock;

		private static readonly DefaultJsonNameTable NameTable;

		[Nullable(new byte[] { 2, 0, 1, 1, 1 })]
		private static Dictionary<StructMultiKey<Type, Type>, JsonContract> _contractCache;

		public override JsonContract ResolveContract(Type type)
		{
			return null;
		}

		internal override DefaultJsonNameTable GetNameTable()
		{
			return null;
		}
	}
}
