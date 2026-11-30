using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.CargoSeller
{
	[CreateAssetMenu(fileName = "CargoSellViewDescription", menuName = "ScriptableObjects/ViewDescription/CargoSellViewDescription")]
	public class CargoSellerViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public Text<int, Money>.ReadOnly Tip { get; private set; }

		[field: SerializeField]
		public Text<long>.ReadOnly TipCash { get; private set; }
	}
}
