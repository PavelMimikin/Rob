using System.Text;

namespace System.Diagnostics;

internal class ResolvedParameter
{
	public string? Name { get; set; }

	public Type ResolvedType { get; set; }

	public string? Prefix { get; set; }

	public bool IsDynamicType { get; set; }

	public ResolvedParameter(Type resolvedType)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public StringBuilder Append(StringBuilder sb)
	{
		return null;
	}

	protected virtual void AppendTypeName(StringBuilder sb)
	{
	}
}
