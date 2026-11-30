using System.Runtime.CompilerServices;
using System.Text;

namespace System.Diagnostics
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class ResolvedParameter
	{
		[Nullable(2)]
		[field: Nullable(2)]
		public string Name
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		public Type ResolvedType { get; set; }

		[Nullable(2)]
		[field: Nullable(2)]
		public string Prefix
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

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
}
