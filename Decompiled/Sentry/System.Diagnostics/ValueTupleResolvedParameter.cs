using System.Collections.Generic;
using System.Text;

namespace System.Diagnostics;

internal class ValueTupleResolvedParameter : ResolvedParameter
{
	public IList<string?> TupleNames { get; }

	public ValueTupleResolvedParameter(Type resolvedType, IList<string?> tupleNames)
		: base(null)
	{
	}

	protected override void AppendTypeName(StringBuilder sb)
	{
	}

	private void AppendValueTupleParameterName(StringBuilder sb, Type parameterType)
	{
	}
}
