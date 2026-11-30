using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Constructor | AttributeTargets.Method, Inherited = false)]
	internal sealed class RequiresDynamicCodeAttribute : Attribute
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

		public RequiresDynamicCodeAttribute(string message)
		{
		}
	}
}
