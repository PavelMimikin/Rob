using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.CompilerServices
{
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.compilerfeaturerequiredattribute")]
	internal sealed class CompilerFeatureRequiredAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string _003CFeatureName_003Ek__BackingField;

		public const string RefStructs = "RefStructs";

		public const string RequiredMembers = "RequiredMembers";

		public string FeatureName
		{
			[CompilerGenerated]
			get
			{
				return _003CFeatureName_003Ek__BackingField;
			}
		}

		public bool IsOptional { get; set; }

		public CompilerFeatureRequiredAttribute(string featureName)
		{
		}
	}
}
