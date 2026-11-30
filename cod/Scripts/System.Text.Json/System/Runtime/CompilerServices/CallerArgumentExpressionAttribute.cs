namespace System.Runtime.CompilerServices
{
	[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
	internal sealed class CallerArgumentExpressionAttribute : Attribute
	{
		private readonly string ParameterName;

		public CallerArgumentExpressionAttribute(string parameterName)
		{
		}
	}
}
