using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	internal class GraphQLRequestContent
	{
		[Nullable(1)]
		private static readonly Regex Expression;

		[Nullable(1)]
		[CompilerGenerated]
		private readonly IReadOnlyDictionary<string, object> _003CItems_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CRequestContent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CQuery_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003COperationName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003COperationType_003Ek__BackingField;

		[Nullable(1)]
		private static JsonSerializerOptions SerializerOptions
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		[Nullable(1)]
		private IReadOnlyDictionary<string, object> Items
		{
			[NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}

		internal string RequestContent
		{
			[CompilerGenerated]
			get
			{
				return _003CRequestContent_003Ek__BackingField;
			}
		}

		public string Query
		{
			[CompilerGenerated]
			get
			{
				return _003CQuery_003Ek__BackingField;
			}
		}

		public string OperationName
		{
			[CompilerGenerated]
			get
			{
				return _003COperationName_003Ek__BackingField;
			}
		}

		public string OperationType
		{
			[CompilerGenerated]
			get
			{
				return _003COperationType_003Ek__BackingField;
			}
		}

		public GraphQLRequestContent(string requestContent, SentryOptions options = null)
		{
		}

		[NullableContext(1)]
		public string OperationNameOrFallback()
		{
			return null;
		}

		[NullableContext(1)]
		public string OperationTypeOrFallback()
		{
			return null;
		}
	}
}
