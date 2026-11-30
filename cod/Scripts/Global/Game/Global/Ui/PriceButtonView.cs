using Kefir.InspectorAttributes;
using UI;
using UnityEngine;

namespace Game.Global.UI
{
	public class PriceButtonView : MonoBehaviour
	{
		[SerializeField]
		[TooltipIcon("Цена на кнопке", null)]
		private TextLabel<Money> _price;

		[SerializeField]
		[TooltipIcon("Полная цена над ценой, перечёркнута полоской", null)]
		private TextLabel<Money> _fullPrice;

		[SerializeField]
		[TooltipIcon("Блок полной цены: виден, когда цена со скидкой", null)]
		private GameObject _fullPriceRoot;

		private bool? _fullPriceRootIsActive;

		[field: SerializeField]
		[field: TooltipIcon("Кнопка покупки", null)]
		public CompositeButtonView Button { get; private set; }

		public void SetPrice(Money price)
		{
		}

		public void SetPrice(Money price, Money fullPrice)
		{
		}
	}
}
