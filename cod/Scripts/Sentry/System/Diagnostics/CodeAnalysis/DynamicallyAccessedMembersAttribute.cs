using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.GenericParameter, Inherited = false)]
	internal sealed class DynamicallyAccessedMembersAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly DynamicallyAccessedMemberTypes _003CMemberTypes_003Ek__BackingField;

		public DynamicallyAccessedMemberTypes MemberTypes
		{
			[CompilerGenerated]
			get
			{
				return _003CMemberTypes_003Ek__BackingField;
			}
		}

		public DynamicallyAccessedMembersAttribute(DynamicallyAccessedMemberTypes memberTypes)
		{
		}
	}
}
