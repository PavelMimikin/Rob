using ColorTheme;
using Game.Battle.Markers.Views;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Markers.Markers3D.View.Components
{
	public class ImageIconMarker3DViewComponent : MarkerIconView
	{
		[SerializeField]
		private GraphicsPalette _palette;

		[field: SerializeField]
		public Image Image { get; private set; }

		public override void SetIcon(Sprite value, PaletteColor color)
		{
		}

		public override void SetIcon(Sprite value)
		{
		}

		public override void SetColor(Color value)
		{
		}
	}
}
