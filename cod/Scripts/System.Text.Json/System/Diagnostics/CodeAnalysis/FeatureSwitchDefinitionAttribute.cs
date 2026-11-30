namespace System.Diagnostics.CodeAnalysis
{
	[AttributeUsage(AttributeTargets.Property, Inherited = false)]
	internal sealed class FeatureSwitchDefinitionAttribute : Attribute
	{
		private readonly string SwitchName;

		public FeatureSwitchDefinitionAttribute(string switchName)
		{
		}
	}
}
