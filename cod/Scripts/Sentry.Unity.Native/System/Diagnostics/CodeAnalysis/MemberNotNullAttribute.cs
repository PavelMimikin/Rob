using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class MemberNotNullAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string[] _003CMembers_003Ek__BackingField;

		public string[] Members
		{
			[CompilerGenerated]
			get
			{
				return _003CMembers_003Ek__BackingField;
			}
		}

		public MemberNotNullAttribute(string member)
		{
		}

		public MemberNotNullAttribute(params string[] members)
		{
		}
	}
}
