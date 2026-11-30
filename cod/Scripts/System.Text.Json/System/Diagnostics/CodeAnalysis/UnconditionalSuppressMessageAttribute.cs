using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	[AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = true)]
	internal sealed class UnconditionalSuppressMessageAttribute : Attribute
	{
		private readonly string Category;

		private readonly string CheckId;

		[CompilerGenerated]
		private string _003CJustification_003Ek__BackingField;

		public string Justification
		{
			[CompilerGenerated]
			set
			{
				_003CJustification_003Ek__BackingField = value;
			}
		}

		public UnconditionalSuppressMessageAttribute(string category, string checkId)
		{
		}
	}
}
