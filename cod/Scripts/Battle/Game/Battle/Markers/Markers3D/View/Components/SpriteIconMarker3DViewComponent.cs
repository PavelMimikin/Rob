using ColorTheme;
using Game.Battle.Markers.Views;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.View.Components
{
	public sealed class SpriteIconMarker3DViewComponent : MarkerIconView
	{
		[field: SerializeField]
		public SpriteRenderer SpriteRenderer { get; private set; }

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
