using System;
using Core;
using Framework.Core.Identified;
using Models.References.Car.Upgrades;
using UnityEngine;

namespace Game.Battle.Car
{
	[Serializable]
	public class CarEngineConfigWithECOViewDescription : CarEngineConfigViewDescription, IIdentified, ISerializationCallbackReceiver
	{
		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public IdentifiedProperty<EcuCarUpgradeDescription> Identified { get; private set; }
	}
}
