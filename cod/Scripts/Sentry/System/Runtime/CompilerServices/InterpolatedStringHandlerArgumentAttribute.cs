using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.CompilerServices
{
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	[AttributeUsage(AttributeTargets.Parameter)]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.interpolatedstringhandlerargumentattribute")]
	internal sealed class InterpolatedStringHandlerArgumentAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string[] _003CArguments_003Ek__BackingField;

		public string[] Arguments
		{
			[CompilerGenerated]
			get
			{
				return _003CArguments_003Ek__BackingField;
			}
		}

		public InterpolatedStringHandlerArgumentAttribute(string argument)
		{
		}

		public InterpolatedStringHandlerArgumentAttribute(params string[] arguments)
		{
		}
	}
}
