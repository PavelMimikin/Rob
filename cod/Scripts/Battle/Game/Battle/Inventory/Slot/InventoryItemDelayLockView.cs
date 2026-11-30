using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Battle.Inventory.Slot
{
	public class InventoryItemDelayLockView : MonoBehaviour
	{
		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private AlphaCanvasGroupTweenAnimation _loopAnimation;

		public bool IsPlaying
		{
			get
			{
				return false;
			}
		}

		public void Play()
		{
		}

		public void Stop()
		{
		}

		private void OnDisable()
		{
		}
	}
}
