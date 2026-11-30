using Game.Battle.EntityModel.Plot;
using Game.Battle.Target;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Battle.EntityModel.CargoExchanger
{
	public class CargoExchangerView : MonoBehaviour
	{
		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public Transform FirstLookMarkerRoot { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; set; }

		[field: SerializeField]
		public Transform[] CargoParents { get; private set; }

		[field: TooltipIcon("Куча наличности верстака отмывки — отображает текущую сумму. Устанавливается при генерации", null)]
		[field: SerializeField]
		private CashLootNodeView _cashLootNodeView { get; set; }

		public void SetCashAmount(int amount)
		{
		}
	}
}
