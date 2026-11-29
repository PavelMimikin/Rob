using System;
using System.Reflection;

namespace Tripolygon.UModelerX.Runtime;

[AttributeUsage(AttributeTargets.Class)]
public class PriorityAttribute : Attribute
{
	public int Priority { get; }

	public PriorityAttribute(int priority)
	{
	}

	public static int GetPriority(Type type)
	{
		return 0;
	}

	public static int GetPriority(MemberInfo memberInfo)
	{
		return 0;
	}
}
