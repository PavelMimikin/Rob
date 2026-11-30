using ColorTheme;
using UnityEngine;

namespace Game.Battle.Markers.Views
{
	public abstract class MarkerIconView : MonoBehaviour
	{
		public abstract void SetIcon(Sprite value, PaletteColor color);

		public abstract void SetIcon(Sprite value);

		public abstract void SetColor(Color value);
	}
}
