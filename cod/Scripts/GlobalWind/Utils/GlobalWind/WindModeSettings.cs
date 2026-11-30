using System;
using UnityEngine;

namespace Utils.GlobalWind
{
	[Serializable]
	public class WindModeSettings
	{
		[Range(1f, 20f)]
		public int ChangeWindDirectionTimes;

		[Range(1f, 20f)]
		public int ChangeSpeedForEachWindDirectionTimes;

		[Range(1f, 10f)]
		public int WindChangeSpeedWhenChangingDirectionDuration;

		[Range(1f, 10f)]
		public int WindChangeSpeedDuration;

		[Range(1f, 5f)]
		public int WindZeroingDuration;

		[Range(0f, 1f)]
		public float MinTargetWindStrength;

		[Range(0f, 1f)]
		public float MaxTargetWindStrength;
	}
}
