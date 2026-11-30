using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.Collections;

namespace Tripolygon.UModeler.Models
{
	[TupleElementNames(new string[] { "order", "memberInfo" })]
	internal sealed class DependencyTargetCollection : SortedCollection<ValueTuple<int, MemberInfo>>
	{
		public DependencyTargetCollection()
			: base((Comparison<ValueTuple<int, MemberInfo>>)null)
		{
		}

		private static int Compare([TupleElementNames(new string[] { "order", "memberInfo" })] ValueTuple<int, MemberInfo> x, [TupleElementNames(new string[] { "order", "memberInfo" })] ValueTuple<int, MemberInfo> y)
		{
			return 0;
		}
	}
}
