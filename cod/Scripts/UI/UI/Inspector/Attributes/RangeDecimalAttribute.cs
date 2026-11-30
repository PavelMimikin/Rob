using System.Runtime.CompilerServices;
using UnityEngine;

namespace UI.Inspector.Attributes
{
	public class RangeDecimalAttribute : PropertyAttribute
	{
		[CompilerGenerated]
		private readonly float _003CMin_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMax_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDecimals_003Ek__BackingField;

		public float Min
		{
			[CompilerGenerated]
			get
			{
				return _003CMin_003Ek__BackingField;
			}
		}

		public float Max
		{
			[CompilerGenerated]
			get
			{
				return _003CMax_003Ek__BackingField;
			}
		}

		public int Decimals
		{
			[CompilerGenerated]
			get
			{
				return _003CDecimals_003Ek__BackingField;
			}
		}

		public RangeDecimalAttribute(float min, float max, int decimals = 1)
		{
		}
	}
}
