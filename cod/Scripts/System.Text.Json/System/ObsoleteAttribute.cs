using System.Runtime.CompilerServices;

namespace System
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
	internal sealed class ObsoleteAttribute : Attribute
	{
		private readonly string Message;

		private readonly bool IsError;

		[CompilerGenerated]
		private string _003CDiagnosticId_003Ek__BackingField;

		[CompilerGenerated]
		private string _003CUrlFormat_003Ek__BackingField;

		public string DiagnosticId
		{
			[CompilerGenerated]
			set
			{
				_003CDiagnosticId_003Ek__BackingField = value;
			}
		}

		public string UrlFormat
		{
			[CompilerGenerated]
			set
			{
				_003CUrlFormat_003Ek__BackingField = value;
			}
		}

		public ObsoleteAttribute(string message)
		{
		}

		public ObsoleteAttribute(string message, bool error)
		{
		}
	}
}
