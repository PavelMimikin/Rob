using Game.Global.Inventory.Reveal.Views;
using UnityEngine;

namespace Game.Battle.Achievement.StickerFx
{
	public class StickerShineFxAnimation : MonoBehaviour
	{
		[SerializeField]
		private InventoryItemCellShineFxView _view;

		[SerializeField]
		private Material _material;

		[SerializeField]
		private RevealShineFxSettings _settings;

		[SerializeField]
		private float _progress;

		private bool _isShining;

		private void OnDidApplyAnimationProperties()
		{
		}
	}
}
