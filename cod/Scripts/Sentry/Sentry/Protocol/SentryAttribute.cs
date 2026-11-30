using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Sentry.Protocol
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	[DebuggerDisplay("\\{ Value = {Value}, Type = {Type} \\}")]
	internal struct SentryAttribute
	{
		[Nullable(2)]
		[CompilerGenerated]
		private readonly object _003CValue_003Ek__BackingField;

		[Nullable(2)]
		[CompilerGenerated]
		private readonly string _003CType_003Ek__BackingField;

		[Nullable(2)]
		public object Value
		{
			[NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CValue_003Ek__BackingField;
			}
		}

		[Nullable(2)]
		public string Type
		{
			[NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		internal static SentryAttribute CreateString(object value)
		{
			return default(SentryAttribute);
		}

		internal static SentryAttribute CreateBoolean(object value)
		{
			return default(SentryAttribute);
		}

		internal static SentryAttribute CreateInteger(object value)
		{
			return default(SentryAttribute);
		}

		internal static SentryAttribute CreateDouble(object value)
		{
			return default(SentryAttribute);
		}

		public SentryAttribute(object value)
		{
			_003CValue_003Ek__BackingField = null;
			_003CType_003Ek__BackingField = null;
		}

		public SentryAttribute(object value, string type)
		{
			_003CValue_003Ek__BackingField = null;
			_003CType_003Ek__BackingField = null;
		}
	}
}
