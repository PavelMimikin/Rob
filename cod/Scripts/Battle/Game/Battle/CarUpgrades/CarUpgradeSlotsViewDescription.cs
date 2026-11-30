using System.Collections.Generic;
using Models.References.Car.Upgrades;
using UnityEngine;

namespace Game.Battle.CarUpgrades
{
	[CreateAssetMenu(fileName = "CarUpgradeSlotsViewDescription", menuName = "ScriptableObjects/MiniTooltip/CarUpgradeSlotsViewDescription")]
	public class CarUpgradeSlotsViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<CarUpgradeSlotViewDescription> _list;

		private readonly Dictionary<CarUpgradeType, CarUpgradeSlotViewDescription> _dictionary;

		public CarUpgradeSlotViewDescription this[CarUpgradeType type]
		{
			get
			{
				return null;
			}
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		protected virtual void AfterDeserialize()
		{
		}
	}
}
