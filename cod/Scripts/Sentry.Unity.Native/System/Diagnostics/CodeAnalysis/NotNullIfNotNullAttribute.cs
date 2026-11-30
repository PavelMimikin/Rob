using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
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
