using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true)]
	internal sealed class NotNullIfNotNullAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string _003CParameterName_003Ek__BackingField;

		public string ParameterName
		{
			[CompilerGenerated]
			get
			{
				return _003CParameterName_003Ek__BackingField;
			}
		}

		public NotNullIfNotNullAttribute(string parameterName)
		{
		}
	}
}
