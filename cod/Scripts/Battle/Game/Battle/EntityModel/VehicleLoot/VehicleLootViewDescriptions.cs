using AK.Wwise;
using Content.ContentWrappers;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.VehicleLoot
{
	[CreateAssetMenu(fileName = "VehicleLootViewDescriptions", menuName = "ScriptableObjects/ViewDescription/VehicleLootViewDescriptions")]
	public class VehicleLootViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReference _prefab;

		[field: SerializeField]
		public long TriggerMarkerTime { get; private set; }

		[field: SerializeField]
		public LocalizedString Title { get; private set; }

		[field: SerializeField]
		public Event VehicleLootDropSound { get; private set; }

		public PooledLoadedComponentContent<VehicleLootView> View { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
