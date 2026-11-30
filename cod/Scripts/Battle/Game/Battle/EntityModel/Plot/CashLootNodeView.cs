using AK.Wwise;
using Game.Battle.Entities.Plot.CashLoot;
using Game.Battle.Target;
using Kefir.InspectorAttributes;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.EntityModel.Plot
{
	public class CashLootNodeView : MonoBehaviour
	{
		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Каждому State должен соответствовать свой интервал из MoneyWorkbenchCashPileSizeIntervals. Количество State = количеству интервалов. Empty:[0-1) State1:[1-1000)...StateN[LastValue-∞", "https://confluence.i.kefir.games/pages/viewpage.action?pageId=193784443")]
		public StateGroup CashViewStateGroup { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Каждый интервал соответствует State из CashViewStateGroup. Количество интервалов = количеству State. Empty:[0-1) State1:[1-1000) State2:[1000-)", "https://confluence.i.kefir.games/pages/viewpage.action?pageId=193784443")]
		public int[] MoneyWorkbenchCashPileSizeIntervals { get; private set; }

		[field: SerializeField]
		public Event TakeMoneyEvent { get; private set; }

		[field: SerializeField]
		public Event ArrestEvent { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; set; }

		[field: Tooltip("May be null")]
		[field: SerializeField]
		public CashZone CashZone { get; private set; }

		public void SetCashAmount(int amount)
		{
		}

		private void OnValidate()
		{
		}
	}
}
