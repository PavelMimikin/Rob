using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class JsonSerializerInternalBase
	{
		[NullableContext(0)]
		private class ReferenceEqualsEqualityComparer : IEqualityComparer<object>
		{
			[NullableContext(2)]
			bool IEqualityComparer<object>.Equals(object x, object y)
			{
				return false;
			}

			[NullableContext(1)]
			int IEqualityComparer<object>.GetHashCode(object obj)
			{
				return 0;
			}
		}

		[Nullable(2)]
		private ErrorContext _currentErrorContext;

		[Nullable(new byte[] { 2, 1, 1 })]
		private BidirectionalDictionary<string, object> _mappings;

		internal readonly JsonSerializer Serializer;

		[Nullable(2)]
		internal readonly ITraceWriter TraceWriter;

		[Nullable(2)]
		protected JsonSerializerProxy InternalSerializer;

		internal BidirectionalDictionary<string, object> DefaultReferenceMappings
		{
			get
			{
				return null;
			}
		}

		protected JsonSerializerInternalBase(JsonSerializer serializer)
		{
		}

		protected NullValueHandling ResolvedNullValueHandling([Nullable(2)] JsonObjectContract containerContract, JsonProperty property)
		{
			return NullValueHandling.Include;
		}

		private ErrorContext GetErrorContext([Nullable(2)] object currentObject, [Nullable(2)] object member, string path, Exception error)
		{
			return null;
		}

		protected void ClearErrorContext()
		{
		}

		[NullableContext(2)]
		protected bool IsErrorHandled(object currentObject, JsonContract contract, object keyValue, IJsonLineInfo lineInfo, [Nullable(1)] string path, [Nullable(1)] Exception ex)
		{
			return false;
		}
	}
}
