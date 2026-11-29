using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class DebugGUIGraphAttribute : Attribute
{
	public float min { get; private set; }

	public float max { get; private set; }

	public Color color
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public int group { get; private set; }

	public bool autoScale { get; private set; }

	public DebugGUIGraphAttribute(float r = 1f, float g = 1f, float b = 1f, float min = 0f, float max = 1f, int group = 0, bool autoScale = true)
	{
	}
}
