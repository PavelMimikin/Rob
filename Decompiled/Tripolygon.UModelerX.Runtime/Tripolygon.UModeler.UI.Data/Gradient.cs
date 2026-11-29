using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModeler.UI.Data;

[Serializable]
[TypeConverter]
public struct Gradient : IEquatable<Gradient>
{
	public GradientColorKey[] colorKeys { get; set; }

	public GradientAlphaKey[] alphaKeys { get; set; }

	public GradientMode mode
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public static Gradient Empty { get; }

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(Gradient other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(Gradient gradient1, Gradient gradient2)
	{
		return false;
	}

	public static bool operator !=(Gradient gradient1, Gradient gradient2)
	{
		return false;
	}

	public static implicit operator Gradient(Gradient gradient)
	{
		return null;
	}

	public static implicit operator Gradient(Gradient gradient)
	{
		return default;
	}

	public Vector4[] GetColors()
	{
		return null;
	}

	public float[] GetColorTimes()
	{
		return null;
	}

	public float[] GetAlpha()
	{
		return null;
	}

	public float[] GetAlphaTimes()
	{
		return null;
	}
}
