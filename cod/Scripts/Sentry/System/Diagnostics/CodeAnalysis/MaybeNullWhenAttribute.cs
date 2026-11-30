using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class MaybeNullWhenAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly bool _003CReturnValue_003Ek__BackingField;

		public bool ReturnValue
		{
			[CompilerGenerated]
			get
			{
				return _003CReturnValue_003Ek__BackingField;
			}
		}

		public MaybeNullWhenAttribute(bool returnValue)
		{
		}
	}
}
