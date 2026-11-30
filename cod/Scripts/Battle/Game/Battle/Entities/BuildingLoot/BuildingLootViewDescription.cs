using Content.ContentWrappers;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.Entities.BuildingLoot
{
	[CreateAssetMenu(fileName = "BuildingLootViewDescription", menuName = "ScriptableObjects/ViewDescription/BuildingLootViewDescription")]
	public class BuildingLootViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private float _markersSwitchDistance;

		[SerializeField]
		private AssetReference _lootView;

		public float MarkersSwitchDistanceSqr { get; private set; }

		public LoadedComponentContent<BuildingLootView> LootView { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
