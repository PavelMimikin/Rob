using AK.Wwise;
using Content.ContentWrappers;
using Game.Battle.EntityModel.Loot;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle
{
	[CreateAssetMenu(fileName = "LootViewDescriptions", menuName = "ScriptableObjects/ViewDescription/LootViewDescriptions")]
	public class LootViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReference _lootEntityView;

		public LoadedComponentContent<LootEntityView> LootEntityView { get; private set; }

		[field: SerializeField]
		public long TriggerMarkerTime { get; private set; }

		[field: SerializeField]
		public Event BagDropEvent { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
