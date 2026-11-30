using Game.Global.Rare;
using TMPro;
using UI;
using UnityEngine;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle.Ui.ResourceNotification
{
	public class ResourceNotificationView : MonoBehaviour
	{
		private enum IconGroupStatus
		{
			Item = 0,
			Progress = 1,
			Total = 2,
			CopSalary = 3
		}

		[SerializeField]
		private ImageExtend _icon;

		[SerializeField]
		private ImageExtend _shadowIcon;

		[SerializeField]
		private TextMeshProUGUI _count;

		[SerializeField]
		private TextMeshProUGUI _name;

		[SerializeField]
		public TweenGroup AddAnimation;

		[SerializeField]
		public TweenGroup RemoveAnimation;

		[SerializeField]
		private StateGroup _itemTypeStateGroup;

		[SerializeField]
		private StateGroup _itemStatusState;

		[SerializeField]
		private StateGroup _itemIconGroupState;

		[SerializeField]
		private RareView _decorRare;

		public void SetValue(ResourceNotificationMessage message)
		{
		}

		private void SetItemValue(ResourceNotificationMessage message)
		{
		}

		private void SetCumulativeItemValue(ResourceNotificationMessage message)
		{
		}

		private void SetCashValue(ResourceNotificationMessage message)
		{
		}

		private void SetCopSalaryValue(ResourceNotificationMessage message)
		{
		}
	}
}
