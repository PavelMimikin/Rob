using System.Collections.Generic;
using ColorTheme;
using Content.ContentWrappers;
using Game.Battle.EntityModel.Cargo;
using Game.Battle.EntityModel.CargoExchanger;
using Models.References;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Battle.LocationEvents
{
	public class LocationEventsViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReference _takeCargoPrefab;

		[SerializeField]
		private AssetReference _interacCargoPointPrefab;

		private readonly Dictionary<LocationEventDescription, LocationEventViewDescription> _events;

		[field: SerializeField]
		public LocalizedString TakeCargoDescription { get; set; }

		[field: SerializeField]
		public PaletteColor PrepareColor { get; private set; }

		[field: SerializeField]
		public PaletteColor ActiveColor { get; private set; }

		[Tooltip("Время указанно в милисекундах(1сек = 1000мс)")]
		[field: SerializeField]
		public long EndEventTimeDuration { get; private set; }

		[field: SerializeField]
		public LocationEventViewDescription[] Events { get; set; }

		[field: SerializeField]
		public LocalizedString NoRobberEventsMessage { get; set; }

		[field: SerializeField]
		public LocalizedString GetRobberRoleMessage { get; set; }

		public LocationEventViewDescription this[LocationEventDescription eventDescription]
		{
			get
			{
				return null;
			}
		}

		public PooledLoadedComponentContent<CargoExchangerView> TakeCargo { get; private set; }

		public PooledLoadedComponentContent<CargoView> InteractCargoPoint { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
