namespace System.Diagnostics.CodeAnalysis
{
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	internal sealed class MaybeNullWhenAttribute : Attribute
	{
		private readonly bool ReturnValue;

		public MaybeNullWhenAttribute(bool returnValue)
		{
		}
	}
}
