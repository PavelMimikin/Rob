using System;
using System.Reflection;
using Tripolygon.UModeler.Collections;

namespace Tripolygon.UModeler.Models;

internal sealed class DependencyTargetCollection : SortedCollection<(int order, MemberInfo memberInfo)>
{
	public DependencyTargetCollection()
		: base((Comparison<(int, MemberInfo)>)null)
	{
	}

	private static int Compare((int order, MemberInfo memberInfo) x, (int order, MemberInfo memberInfo) y)
	{
		return 0;
	}
}
