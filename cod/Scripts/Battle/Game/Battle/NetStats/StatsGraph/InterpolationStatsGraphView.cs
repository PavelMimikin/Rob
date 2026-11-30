using System;
using System.Runtime.CompilerServices;
using Game.Battle.NetStats.InterpolationStats;
using TMPro;
using UnityEngine;

namespace Game.Battle.NetStats.StatsGraph
{
	[TupleElementNames(new string[] { "value", "state" })]
	public class InterpolationStatsGraphView : StatsGraphView<ValueTuple<int, InterpolationState>>
	{
		[SerializeField]
		public TextMeshProUGUI MaxValue;

		[SerializeField]
		private Color32 _interpolationColor;

		[SerializeField]
		private Color32 _interpolationBackgroundColor;

		[SerializeField]
		private Color32 _extrapolationColor;

		[SerializeField]
		private Color32 _extrapolationBackgroundColor;

		protected override void FillColumn([TupleElementNames(new string[] { "value", "state" })] ValueTuple<int, InterpolationState> data, Color32[] textureData, int width, int height, int x)
		{
		}

		private ValueTuple<Color32, Color32> GetColorsByState(InterpolationState state)
		{
			return default(ValueTuple<Color32, Color32>);
		}
	}
}
