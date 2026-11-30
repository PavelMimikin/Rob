using Game.Battle.Laptop.ShopBuy;
using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.Entities.BuyerEntity
{
	public class BuyerView : MonoBehaviour
	{
		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public InventoryFilterViewDescription[] Filters { get; private set; }
	}
}
