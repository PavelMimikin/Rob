using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace UI;

[HelpURL("https://confluence.i.kefir.games/display/TPSO/UI+Graph+View")]
public class UiGraphView : MonoBehaviour
{
	[field: SerializeField]
	public ScrollRect ScrollRect { get; private set; }

	[field: SerializeField]
	public PointerButtonView ButtonView { get; private set; }

	[field: Space]
	[field: SerializeField]
	public UiGraphGridView GridView { get; private set; }

	[field: SerializeField]
	public UiGraphLineView LineView { get; private set; }

	[field: SerializeField]
	public UiGraphTooltipView TooltipView { get; private set; }

	public Vector2 ScrollValue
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

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void SetHorizontalAxis(long min, long max, long interval, long highlightedInterval = 0L)
	{
	}

	public void SetVerticalAxis(long min, long max, long interval, long highlightedInterval = 0L)
	{
	}

	public void SetPoints(List<UiGraphLineView.Point> points)
	{
	}

	public void SetLabels(List<UiGraphGridView.AxisLabel> horizontalLabels, List<UiGraphGridView.AxisLabel> verticalLabels)
	{
	}

	private void OnScroll(Vector2 value)
	{
	}

	public void RebuildLayout()
	{
	}
}
