using System.Collections.Generic.Enumerable;
using System.Reflection;
using System.Text;

namespace System.Diagnostics;

internal class ResolvedMethod
{
	public MethodBase? MethodBase { get; set; }

	public Type? DeclaringType { get; set; }

	public bool IsAsync { get; set; }

	public bool IsLambda { get; set; }

	public ResolvedParameter? ReturnParameter { get; set; }

	public string? Name { get; set; }

	public int? Ordinal { get; set; }

	public string? GenericArguments { get; set; }

	public Type[]? ResolvedGenericArguments { get; set; }

	public MethodBase? SubMethodBase { get; set; }

	public string? SubMethod { get; set; }

	public EnumerableIList<ResolvedParameter> Parameters { get; set; }

	public EnumerableIList<ResolvedParameter> SubMethodParameters { get; set; }

	public int RecurseCount { get; internal set; }

	internal bool IsSequentialEquivalent(ResolvedMethod obj)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	public StringBuilder Append(StringBuilder builder)
	{
		return null;
	}

	public StringBuilder Append(StringBuilder builder, bool fullName)
	{
		return null;
	}

	private StringBuilder AppendDeclaringTypeName(StringBuilder builder, bool fullName = true)
	{
		return null;
	}
}
