using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Inventory.Slot
{
	public class EquipSlotView : MonoBehaviour, ISlotIconView
	{
		[SerializeField]
		private ImageExtend _emptyIcon;

		[SerializeField]
		private Image _emptyBack;

		[SerializeField]
		private ImageExtend _lockIcon;

		private bool? _emptyIconEnabled;

		private bool? _emptyBackEnabled;

		private bool? _lockIconEnabled;

		public void SetIcon()
		{
		}

		public void SetEmpty()
		{
		}

		public void SetLock()
		{
		}

		private void UpdateEnabled(bool emptyIconEnabled, bool emptyBackEnabled, bool lockIconEnabled)
		{
		}
	}
}
