using System.Collections.Generic;
using ColorTheme;
using Content.ContentWrappers;
using UnityEngine;

namespace Game.Battle.Markers.Sound
{
	public class SoundMarkerView : MonoBehaviour, IComponentContent
	{
		[SerializeField]
		private RectTransform _content;

		[SerializeField]
		private RectTransform _icon;

		[SerializeField]
		private List<GraphicsPalette> _paletteElements;

		[field: SerializeField]
		public MarkerView MarkerView { get; private set; }

		public void SetColor(PaletteColor color)
		{
		}

		public void SetRadiusOffset(float offset, float angle)
		{
		}

		public void SetIconRotation(float rotation)
		{
		}

		public void ResetView()
		{
		}

		public void ResetOnDisposeContent()
		{
		}
	}
}
