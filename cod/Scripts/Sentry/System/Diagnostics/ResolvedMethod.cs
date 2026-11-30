using System.Collections.Generic.Enumerable;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace System.Diagnostics
{
	[NullableContext(2)]
	[Nullable(0)]
	internal class ResolvedMethod
	{
		public MethodBase MethodBase { get; set; }

		public Type DeclaringType { get; set; }

		public bool IsAsync { get; set; }

		public bool IsLambda { get; set; }

		public ResolvedParameter ReturnParameter { get; set; }

		public string Name { get; set; }

		public int? Ordinal { get; set; }

		public string GenericArguments { get; set; }

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public Type[] ResolvedGenericArguments
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		public MethodBase SubMethodBase { get; set; }

		public string SubMethod { get; set; }

		[Nullable(new byte[] { 0, 1 })]
		[field: Nullable(new byte[] { 0, 1 })]
		public EnumerableIList<ResolvedParameter> Parameters
		{
			get; [param: Nullable(new byte[] { 0, 1 })]
			set;
		}

		[Nullable(new byte[] { 0, 1 })]
		[field: Nullable(new byte[] { 0, 1 })]
		public EnumerableIList<ResolvedParameter> SubMethodParameters
		{
			get; [param: Nullable(new byte[] { 0, 1 })]
			set;
		}

		public int RecurseCount { get; internal set; }

		[NullableContext(1)]
		internal bool IsSequentialEquivalent(ResolvedMethod obj)
		{
			return false;
		}

		[NullableContext(1)]
		public override string ToString()
		{
			return null;
		}

		[NullableContext(1)]
		public StringBuilder Append(StringBuilder builder)
		{
			return null;
		}

		[NullableContext(1)]
		public StringBuilder Append(StringBuilder builder, bool fullName)
		{
			return null;
		}

		[NullableContext(1)]
		private StringBuilder AppendDeclaringTypeName(StringBuilder builder, bool fullName = true)
		{
			return null;
		}
	}
}
