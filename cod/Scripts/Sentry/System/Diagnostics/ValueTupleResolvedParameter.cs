using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace System.Diagnostics
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class ValueTupleResolvedParameter : ResolvedParameter
	{
		[Nullable(new byte[] { 1, 2 })]
		[CompilerGenerated]
		private readonly IList<string> _003CTupleNames_003Ek__BackingField;

		[Nullable(new byte[] { 1, 2 })]
		public IList<string> TupleNames
		{
			[CompilerGenerated]
			get
			{
				return _003CTupleNames_003Ek__BackingField;
			}
		}

		public ValueTupleResolvedParameter(Type resolvedType, [Nullable(new byte[] { 1, 2 })] IList<string> tupleNames)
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
}
