using AK.Wwise;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.CargoExchanger
{
	[CreateAssetMenu(fileName = "CargoExchangerViewDescriptions", menuName = "ScriptableObjects/ViewDescription/CargoExchangerViewDescriptions")]
	public class CargoExchangerViewDescriptions : ScriptableObject
	{
		[field: SerializeField]
		public LocalizedString NameString { get; private set; }

		[field: SerializeField]
		public Event PutCargoExchangerEvent { get; private set; }
	}
}
