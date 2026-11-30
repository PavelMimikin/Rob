using System.Runtime.CompilerServices;

namespace System
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
	internal sealed class ObsoleteAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string _003CMessage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsError_003Ek__BackingField;

		public string Message
		{
			[CompilerGenerated]
			get
			{
				return _003CMessage_003Ek__BackingField;
			}
		}

		public bool IsError
		{
			[CompilerGenerated]
			get
			{
				return _003CIsError_003Ek__BackingField;
			}
		}

		public string DiagnosticId { get; set; }

		public string UrlFormat { get; set; }

		public ObsoleteAttribute()
		{
		}

		public ObsoleteAttribute(string message)
		{
		}

		public ObsoleteAttribute(string message, bool error)
		{
		}
	}
}
