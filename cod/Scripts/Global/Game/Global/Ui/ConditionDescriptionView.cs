using UI;
using UnityEngine;
using UnityEngine.Localization;
using Utils.UiState;

namespace Game.Global.UI
{
	public class ConditionDescriptionView : MonoBehaviour
	{
		[SerializeField]
		private TextLabel<LocalizedString, Money, Money> _itemAmountText;

		[SerializeField]
		private StateElementBase _hasItemCondition;

		public void Set(LocalizedString item, int count, int needCount, Currency currency)
		{
		}
	}
}
