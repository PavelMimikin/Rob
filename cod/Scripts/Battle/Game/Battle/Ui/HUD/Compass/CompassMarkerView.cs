using ColorTheme;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Ui.HUD.Compass
{
	public class CompassMarkerView : MonoBehaviour
	{
		[SerializeField]
		protected RectTransform _rect;

		[SerializeField]
		protected RectTransform _rectForScale;

		[SerializeField]
		protected Graphic _graphic;

		private float? _anchoredPositionY;

		public void SetPosition(float x)
		{
		}

		public void SetColor(PaletteColor color)
		{
		}

		public void SetAlpha(float alpha)
		{
		}

		public void SetScale(float scale)
		{
		}
	}
}
