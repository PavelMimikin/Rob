using Core;
using Models.References.Car.Upgrades;
using UnityEngine;

namespace Game.Battle.Car
{
	[CreateAssetMenu(fileName = "CarEngineViewDescription", menuName = "ScriptableObjects/ViewDescription/CarEngineViewDescription")]
	public class CarEngineViewDescription : ViewDescriptions<EcuCarUpgradeDescription, CarEngineConfigWithECOViewDescription>
	{
		[SerializeField]
		private CarEngineConfigViewDescription _default;

		public CarEngineConfigViewDescription GetEngineConfig(EcuCarUpgradeDescription ecu)
		{
			return null;
		}

		protected override void AfterDeserialize()
		{
		}
	}
}
