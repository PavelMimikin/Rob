namespace System.Reflection
{
	internal static class TypeAttributesExtensions
	{
		private const TypeAttributes Forwarder = (TypeAttributes)2097152;

		private const TypeAttributes NestedMask = TypeAttributes.NestedFamANDAssem;

		public static bool IsForwarder(this TypeAttributes flags)
		{
			return false;
		}

		public static bool IsNested(this TypeAttributes flags)
		{
			return false;
		}
	}
}
