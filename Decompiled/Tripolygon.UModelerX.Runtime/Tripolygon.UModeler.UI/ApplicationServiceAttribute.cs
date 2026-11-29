using System;
using UnityEngine;

namespace Tripolygon.UModeler.UI;

[AttributeUsage(AttributeTargets.Class)]
public class ApplicationServiceAttribute : Attribute
{
	private RuntimePlatform[] platforms;

	public Type[] ServiceTypes { get; }

	public Type Scope { get; set; }

	public int Order { get; set; }

	public bool AllowNull { get; set; }

	public Type ElementType { get; set; }

	public RuntimePlatform[] Platforms
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public ApplicationServiceAttribute(params Type[] serviceTypes)
	{
	}
}
