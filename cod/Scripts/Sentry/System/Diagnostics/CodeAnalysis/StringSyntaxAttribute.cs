using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	[NullableContext(1)]
	[Nullable(0)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
	internal sealed class StringSyntaxAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string _003CSyntax_003Ek__BackingField;

		[Nullable(new byte[] { 1, 2 })]
		[CompilerGenerated]
		private readonly object[] _003CArguments_003Ek__BackingField;

		public const string CompositeFormat = "CompositeFormat";

		public const string DateOnlyFormat = "DateOnlyFormat";

		public const string DateTimeFormat = "DateTimeFormat";

		public const string EnumFormat = "EnumFormat";

		public const string GuidFormat = "GuidFormat";

		public const string Json = "Json";

		public const string NumericFormat = "NumericFormat";

		public const string Regex = "Regex";

		public const string TimeOnlyFormat = "TimeOnlyFormat";

		public const string TimeSpanFormat = "TimeSpanFormat";

		public const string Uri = "Uri";

		public const string Xml = "Xml";

		public string Syntax
		{
			[CompilerGenerated]
			get
			{
				return _003CSyntax_003Ek__BackingField;
			}
		}

		[Nullable(new byte[] { 1, 2 })]
		public object[] Arguments
		{
			[CompilerGenerated]
			get
			{
				return _003CArguments_003Ek__BackingField;
			}
		}

		public StringSyntaxAttribute(string syntax)
		{
		}

		public StringSyntaxAttribute(string syntax, [Nullable(new byte[] { 1, 2 })] params object[] arguments)
		{
		}
	}
}
