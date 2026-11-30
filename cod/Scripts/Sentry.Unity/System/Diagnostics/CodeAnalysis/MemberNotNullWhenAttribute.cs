using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class MemberNotNullWhenAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly bool _003CReturnValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string[] _003CMembers_003Ek__BackingField;

		public bool ReturnValue
		{
			[CompilerGenerated]
			get
			{
				return _003CReturnValue_003Ek__BackingField;
			}
		}

		public string[] Members
		{
			[CompilerGenerated]
			get
			{
				return _003CMembers_003Ek__BackingField;
			}
		}

		public MemberNotNullWhenAttribute(bool returnValue, string member)
		{
		}

		public MemberNotNullWhenAttribute(bool returnValue, params string[] members)
		{
		}
	}
}
