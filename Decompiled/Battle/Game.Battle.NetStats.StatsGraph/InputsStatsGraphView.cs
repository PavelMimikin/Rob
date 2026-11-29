using Game.Battle.NetStats.InputsStats;
using TMPro;
using UnityEngine;

namespace Game.Battle.NetStats.StatsGraph;

public class InputsStatsGraphView : StatsGraphView<(int value, InputState state)>
{
	[SerializeField]
	public TextMeshProUGUI MaxValue;

	[SerializeField]
	private Color32 _noInputColor;

	[SerializeField]
	private Color32 _noInputBackgroundColor;

	[SerializeField]
	private Color32 _sentColor;

	[SerializeField]
	private Color32 _sentBackgroundColor;

	[SerializeField]
	private Color32 _deliveredColor;

	[SerializeField]
	private Color32 _deliveredBackgroundColor;

	[SerializeField]
	private Color32 _lateColor;

	[SerializeField]
	private Color32 _lateBackgroundColor;

	protected override void FillColumn((int value, InputState state) data, Color32[] textureData, int width, int height, int x)
	{
	}

	private (Color32, Color32) GetColorsByState(InputState state)
	{
		return default;
	}
}
