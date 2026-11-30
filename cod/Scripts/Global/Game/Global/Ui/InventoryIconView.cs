using ColorTheme;
using UI;
using UnityEngine;

namespace Game.Global.UI
{
	public class InventoryIconView : MonoBehaviour, IItemDurabilityView
	{
		[SerializeField]
		private ImageExtend _icon;

		[SerializeField]
		private GraphicsPalette _iconPalette;

		[SerializeField]
		private ColorStyleViewDescription _colorStyle;

		private bool? _enabled;

		public void SetIcon(Sprite sprite)
		{
		}

		public void SetEmpty()
		{
		}

		public void SetLock()
		{
		}

		public void Clear()
		{
		}

		public void SetBroken(bool value)
		{
		}

		private void UpdateEnabled(bool value)
		{
		}
	}
}
