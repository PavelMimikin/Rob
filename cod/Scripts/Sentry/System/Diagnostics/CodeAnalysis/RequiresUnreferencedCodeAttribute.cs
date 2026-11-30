using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	[NullableContext(1)]
	[Nullable(0)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Constructor | AttributeTargets.Method, Inherited = false)]
	internal sealed class RequiresUnreferencedCodeAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string _003CMessage_003Ek__BackingField;

		public string Message
		{
			[CompilerGenerated]
			get
			{
				return _003CMessage_003Ek__BackingField;
			}
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string Url
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		public RequiresUnreferencedCodeAttribute(string message)
		{
		}
	}
}
