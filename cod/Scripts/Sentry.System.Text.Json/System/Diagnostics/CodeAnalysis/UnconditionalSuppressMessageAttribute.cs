using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	[AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = true)]
	internal sealed class UnconditionalSuppressMessageAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string _003CCategory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CCheckId_003Ek__BackingField;

		public string Category
		{
			[CompilerGenerated]
			get
			{
				return _003CCategory_003Ek__BackingField;
			}
		}

		public string CheckId
		{
			[CompilerGenerated]
			get
			{
				return _003CCheckId_003Ek__BackingField;
			}
		}

		public string Scope { get; set; }

		public string Target { get; set; }

		public string MessageId { get; set; }

		public string Justification { get; set; }

		public UnconditionalSuppressMessageAttribute(string category, string checkId)
		{
		}
	}
}
