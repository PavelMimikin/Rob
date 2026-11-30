using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Runtime.Versioning
{
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal abstract class OSPlatformAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string _003CPlatformName_003Ek__BackingField;

		public string PlatformName
		{
			[CompilerGenerated]
			get
			{
				return _003CPlatformName_003Ek__BackingField;
			}
		}

		protected OSPlatformAttribute(string platformName)
		{
		}
	}
}
