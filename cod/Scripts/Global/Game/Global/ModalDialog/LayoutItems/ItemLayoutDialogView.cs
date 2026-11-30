using Content.ContentWrappers;
using Game.Global.UI;
using Models.References.Inventory;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.ModalDialog.LayoutItems
{
	public class ItemLayoutDialogView : MonoBehaviour, IComponentContent
	{
		[SerializeField]
		private Image _icon;

		[SerializeField]
		private TextMeshProUGUI _price;

		[SerializeField]
		private LoadingView _loadingView;

		[field: SerializeField]
		public EnumStateElement<RarityItem> Rarity { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ModalLayoutItemSize> Size { get; private set; }

		public RectTransform RectTransform
		{
			get
			{
				return null;
			}
		}

		public void SetVisualPlacement(Vector2 sizeDelta, Vector2 pivot, Vector2 anchoredPosition)
		{
		}

		public void SetPrice(Money? money)
		{
		}

		public void SetIcon(Sprite icon)
		{
		}

		public void SetLoading()
		{
		}

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
