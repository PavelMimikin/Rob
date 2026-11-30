namespace System.Diagnostics.CodeAnalysis
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
	internal sealed class StringSyntaxAttribute : Attribute
	{
		private readonly string Syntax;

		private readonly object[] Arguments;

		public StringSyntaxAttribute(string syntax)
		{
		}
	}
}
