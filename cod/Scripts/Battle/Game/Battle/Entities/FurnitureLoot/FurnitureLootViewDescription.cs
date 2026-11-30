using Content.ContentWrappers;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.Entities.FurnitureLoot
{
	[CreateAssetMenu(fileName = "FurnitureLootViewDescription", menuName = "ScriptableObjects/ViewDescription/FurnitureLootViewDescription")]
	public class FurnitureLootViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReference _lootView;

		[field: SerializeField]
		public float MarkersSwitchDistance { get; private set; }

		public LoadedComponentContent<FurnitureLootView> LootView { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
