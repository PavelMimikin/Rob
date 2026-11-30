using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.CompilerServices
{
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	[AttributeUsage(AttributeTargets.Parameter)]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.callerargumentexpressionattribute")]
	internal sealed class CallerArgumentExpressionAttribute : Attribute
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

		public CallerArgumentExpressionAttribute(string parameterName)
		{
		}
	}
}
