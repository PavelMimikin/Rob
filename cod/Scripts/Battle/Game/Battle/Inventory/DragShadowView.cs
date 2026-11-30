using ColorTheme;
using UI;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class DragShadowView : MonoBehaviour
	{
		[SerializeField]
		private ColorStyleViewDescription _color;

		[SerializeField]
		private RectTransform _transform;

		[SerializeField]
		private GraphicsPalette _palette;

		public void SetSize(Vector2 value)
		{
		}

		public void SetState(bool isValid)
		{
		}

		public void SetPosition(Vector2 position)
		{
		}
	}
}
