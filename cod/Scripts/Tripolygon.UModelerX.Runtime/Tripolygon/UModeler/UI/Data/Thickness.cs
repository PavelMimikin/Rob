using System;
using UnityEngine;

namespace Tripolygon.UModeler.UI.Data
{
	public struct Thickness : IEquatable<Thickness>
	{
		private float left;

		private float top;

		private float right;

		private float bottom;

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

		public float Vertical
		{
			get
			{
				return 0f;
			}
		}

		public float Horizontal
		{
			get
			{
				return 0f;
			}
		}

		public Thickness(float length)
		{
			left = 0f;
			top = 0f;
			right = 0f;
			bottom = 0f;
		}

		public Thickness(float left, float top, float right, float bottom)
		{
			this.left = 0f;
			this.top = 0f;
			this.right = 0f;
			this.bottom = 0f;
		}

		public Thickness(float[] values)
		{
			left = 0f;
			top = 0f;
			right = 0f;
			bottom = 0f;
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
			return default(Thickness);
		}

		public static Thickness operator -(Thickness thickness1, Thickness thickness2)
		{
			return default(Thickness);
		}

		public static Thickness operator *(Thickness thickness, float value)
		{
			return default(Thickness);
		}

		public static Thickness operator /(Thickness thickness, float value)
		{
			return default(Thickness);
		}

		public static implicit operator RectOffset(Thickness thickness)
		{
			return null;
		}

		public static implicit operator Thickness(RectOffset rectOffset)
		{
			return default(Thickness);
		}

		public static implicit operator Vector2(Thickness thickness)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static Rect operator -(Rect rect, Thickness thickness)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Rect);
		}

		public static Rect operator +(Rect rect, Thickness thickness)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Rect);
		}

		public static explicit operator float[](Thickness thickness)
		{
			return null;
		}

		public static explicit operator Thickness(float[] values)
		{
			return default(Thickness);
		}

		bool IEquatable<Thickness>.Equals(Thickness other)
		{
			return false;
		}
	}
}
