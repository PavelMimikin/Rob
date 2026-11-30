using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModeler.UI.Data
{
	[Serializable]
	[TypeConverter]
	public struct Gradient : IEquatable<Gradient>
	{
		[CompilerGenerated]
		private static readonly Gradient _003CEmpty_003Ek__BackingField;

		public GradientColorKey[] colorKeys
		{
			[IsReadOnly]
			get;
			set; }

		public GradientAlphaKey[] alphaKeys
		{
			[IsReadOnly]
			get;
			set; }

		public GradientMode mode
		{
			[IsReadOnly]
			get;
			set; }

		public static Gradient Empty
		{
			[CompilerGenerated]
			get
			{
				return _003CEmpty_003Ek__BackingField;
			}
		}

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
			return default(Gradient);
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
}
