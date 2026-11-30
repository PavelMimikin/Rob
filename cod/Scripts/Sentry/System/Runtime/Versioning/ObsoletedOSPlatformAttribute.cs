using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Runtime.Versioning
{
	[NullableContext(2)]
	[Nullable(0)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface, AllowMultiple = true, Inherited = false)]
	internal sealed class ObsoletedOSPlatformAttribute : OSPlatformAttribute
	{
		[CompilerGenerated]
		private readonly string _003CMessage_003Ek__BackingField;

		public string Message
		{
			[CompilerGenerated]
			get
			{
				return _003CMessage_003Ek__BackingField;
			}
		}

		public string Url { get; set; }

		[NullableContext(1)]
		public ObsoletedOSPlatformAttribute(string platformName)
			: base(null)
		{
		}

		[NullableContext(1)]
		public ObsoletedOSPlatformAttribute(string platformName, [Nullable(2)] string message)
			: base(null)
		{
		}
	}
}
