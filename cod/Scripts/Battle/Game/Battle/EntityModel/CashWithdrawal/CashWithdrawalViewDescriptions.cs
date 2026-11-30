using AK.Wwise;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Battle.EntityModel.CashWithdrawal
{
	[CreateAssetMenu(fileName = "CashWithdrawalViewDescription", menuName = "ScriptableObjects/ViewDescription/CashWithdrawalViewDescription")]
	public class CashWithdrawalViewDescriptions : ScriptableObject
	{
		[field: Header("Снятие наличных в Банкомате")]
		[field: TooltipIcon("Успешное снятие наличных в Банкомате.", null)]
		[field: SerializeField]
		public Event AtmConfirm { get; private set; }

		[field: Header("Снятие наличных у НПС")]
		[field: TooltipIcon("Успешное снятие наличных у Банкира.", null)]
		[field: SerializeField]
		public Event BankerConfirm { get; private set; }
	}
}
