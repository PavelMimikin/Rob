using System;

namespace Tripolygon.UModelerX.Runtime;

[AttributeUsage(AttributeTargets.Class)]
public class GroupAttribute : Attribute
{
	public const string Basic = "Basic";

	public string Group { get; }

	public GroupAttribute(object group)
	{
	}

	public static string GetGroup(Type type)
	{
		return null;
	}
}
