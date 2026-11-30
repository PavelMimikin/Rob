using Game.Global.BattlePass;
using Kefir.InspectorAttributes;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.MainMenu.BattlePass
{
	public class MainMenuBattlePassWidgetView : MonoBehaviour
	{
		[SerializeField]
		[TooltipIcon("Арт сезона", null)]
		private Image _art;

		[field: SerializeField]
		[field: TooltipIcon("Клик открывает скин-центр на вкладке сезона", null)]
		public ClickButtonView Button { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Название и таймер до конца сезона", null)]
		public BattlePassSeasonHeaderView Season { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Баланс сезонной валюты с максимумом", null)]
		public BattlePassCurrencyView Currency { get; private set; }

		public void SetArt(Sprite sprite)
		{
		}
	}
}
