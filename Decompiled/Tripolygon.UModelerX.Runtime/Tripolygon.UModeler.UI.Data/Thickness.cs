using System;
using UnityEngine;

namespace Tripolygon.UModeler.UI.Data;

public struct Thickness : IEquatable<Thickness>
{
	private float left = 0f;

	private float top = 0f;

	private float right = 0f;

	private float bottom = 0f;

	public static readonly Thickness Empty;

	public float Left
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float Top
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float Right
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float Bottom
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float Vertical => 0f;

	public float Horizontal => 0f;

	public Thickness(float length)
	{
	}

	public Thickness(float left, float top, float right, float bottom)
	{
	}

	public Thickness(float[] values)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	public static bool operator ==(Thickness pt1, Thickness pt2)
	{
		return false;
	}

	public static bool operator !=(Thickness pt1, Thickness pt2)
	{
		return false;
	}

	public static Thickness operator +(Thickness thickness1, Thickness thickness2)
	{
		return default;
	}

	public static Thickness operator -(Thickness thickness1, Thickness thickness2)
	{
		return default;
	}

	public static Thickness operator *(Thickness thickness, float value)
	{
		return default;
	}

	public static Thickness operator /(Thickness thickness, float value)
	{
		return default;
	}

	public static implicit operator RectOffset(Thickness thickness)
	{
		return null;
	}

	public static implicit operator Thickness(RectOffset rectOffset)
	{
		return default;
	}

	public static implicit operator Vector2(Thickness thickness)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static Rect operator -(Rect rect, Thickness thickness)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static Rect operator +(Rect rect, Thickness thickness)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static explicit operator float[](Thickness thickness)
	{
		return null;
	}

	public static explicit operator Thickness(float[] values)
	{
		return default;
	}

	bool IEquatable<Thickness>.Equals(Thickness other)
	{
		return false;
	}
}
