using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class DoesNotReturnIfAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly bool _003CParameterValue_003Ek__BackingField;

		public bool ParameterValue
		{
			[CompilerGenerated]
			get
			{
				return _003CParameterValue_003Ek__BackingField;
			}
		}

		public DoesNotReturnIfAttribute(bool parameterValue)
		{
		}
	}
}
