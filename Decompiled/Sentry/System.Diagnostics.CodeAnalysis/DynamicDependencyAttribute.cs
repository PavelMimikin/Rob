namespace System.Diagnostics.CodeAnalysis;

[ExcludeFromCodeCoverage]
[DebuggerNonUserCode]
[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
internal sealed class DynamicDependencyAttribute : Attribute
{
	public string? MemberSignature { get; }

	public DynamicallyAccessedMemberTypes MemberTypes { get; }

	public Type? Type { get; }

	public string? TypeName { get; }

	public string? AssemblyName { get; }

	public string? Condition { get; set; }

	public DynamicDependencyAttribute(string memberSignature)
	{
	}

	public DynamicDependencyAttribute(string memberSignature, Type type)
	{
	}

	public DynamicDependencyAttribute(string memberSignature, string typeName, string assemblyName)
	{
	}

	public DynamicDependencyAttribute(DynamicallyAccessedMemberTypes memberTypes, Type type)
	{
	}

	public DynamicDependencyAttribute(DynamicallyAccessedMemberTypes memberTypes, string typeName, string assemblyName)
	{
	}
}
