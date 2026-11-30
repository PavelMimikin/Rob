using UI;
using UnityEngine;

namespace Game.Battle.Inventory.Reveal.Views
{
	[ExecuteAlways]
	public class InventoryItemScanFxView : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _root;

		[SerializeField]
		private ProceduralFrame _scanFrame;

		[SerializeField]
		private AnimationCurve _progressCurve;

		public void SetProgress(float progress)
		{
		}

		public void SetSize(Vector2 size)
		{
		}
	}
}
