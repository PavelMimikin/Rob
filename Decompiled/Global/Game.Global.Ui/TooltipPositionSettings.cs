namespace Game.Global.Ui;

public readonly struct TooltipPositionSettings
{
	public HorizontalAnchor HorizontalAnchor { get; } = HorizontalAnchor.None;

	public VerticalAlignment VerticalTooltipAlignment { get; } = VerticalAlignment.Top;

	public VerticalAlignment VerticalTargetAlignment { get; } = VerticalAlignment.Top;

	public VerticalAnchor VerticalAnchor { get; } = VerticalAnchor.None;

	public HorizontalAlignment HorizontalTooltipAlignment { get; } = HorizontalAlignment.Right;

	public HorizontalAlignment HorizontalTargetAlignment { get; } = HorizontalAlignment.Right;

	public float Padding { get; } = 0f;

	public TooltipMarginModel Margin { get; } = null;

	public bool FlipAnchorWhenNoSpace { get; } = false;

	public bool IsHorizontalAnchor => false;

	public bool IsVerticalAnchor => false;

	public static TooltipPositionSettings Item => default;

	public static TooltipPositionSettings MiniInfo => default;

	public TooltipPositionSettings(HorizontalAnchor horizontalAnchor, VerticalAlignment tooltipAlignment, VerticalAlignment targetAlignment, float padding = 8f, TooltipMarginModel margin = null, bool flipAnchorWhenNoSpace = true)
	{
	}

	public TooltipPositionSettings(VerticalAnchor verticalAnchor, HorizontalAlignment tooltipAlignment, HorizontalAlignment targetAlignment, float padding = 8f, TooltipMarginModel margin = null, bool flipAnchorWhenNoSpace = true)
	{
	}
}
