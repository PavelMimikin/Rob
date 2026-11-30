using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.codeanalysis.experimentalattribute?view=net-8.0")]
	internal sealed class ExperimentalAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string _003CDiagnosticId_003Ek__BackingField;

		public string DiagnosticId
		{
			[CompilerGenerated]
			get
			{
				return _003CDiagnosticId_003Ek__BackingField;
			}
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string UrlFormat
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		public ExperimentalAttribute(string diagnosticId)
		{
		}
	}
}
