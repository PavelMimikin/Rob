using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	[NullableContext(2)]
	[Nullable(0)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	[AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = true)]
	internal sealed class UnconditionalSuppressMessageAttribute : Attribute
	{
		[Nullable(1)]
		[CompilerGenerated]
		private readonly string _003CCategory_003Ek__BackingField;

		[Nullable(1)]
		[CompilerGenerated]
		private readonly string _003CCheckId_003Ek__BackingField;

		[Nullable(1)]
		public string Category
		{
			[NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return _003CCategory_003Ek__BackingField;
			}
		}

		[Nullable(1)]
		public string CheckId
		{
			[NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return _003CCheckId_003Ek__BackingField;
			}
		}

		public string Scope { get; set; }

		public string Target { get; set; }

		public string MessageId { get; set; }

		public string Justification { get; set; }

		[NullableContext(1)]
		public UnconditionalSuppressMessageAttribute(string category, string checkId)
		{
		}
	}
}
