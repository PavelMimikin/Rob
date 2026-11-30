using ColorTheme;
using Content.ContentWrappers;
using Game.Battle.Markers;
using UnityEngine;
using UnityEngine.UI;

public class PingMarkerView : MonoBehaviour, IComponentContent
{
	[SerializeField]
	private RectTransform _iconRectTransform;

	[SerializeField]
	private RectTransform _rectTransform;

	[SerializeField]
	private GraphicsPalette _linePalette;

	[SerializeField]
	private Image _line;

	[field: SerializeField]
	public MarkerView MarkerView { get; private set; }

	public void SetLine(float curY, float rotation)
	{
	}

	public void UnsetLine()
	{
	}

	public void SetLineColor(PaletteColor color)
	{
	}

	public void ResetOnDisposeContent()
	{
	}
}
