using AK.Wwise;
using Content.ContentWrappers;
using Game.MainMenu;
using Game.Realm.BuySettlement;
using Game.Realm.Map.HomeMarker;
using Game.Realm.Sectors;
using Game.Realm.SettlementBuilding;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Rendering;

namespace Game.Realm
{
	public class RealmScreenContent : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReference _scene;

		[SerializeField]
		private AssetReferenceT<VolumeProfile> _volumeProfile;

		[SerializeField]
		private Bank _realmBank;

		[SerializeField]
		private AssetReferenceT<RealmAdditionalMarkersView> _membersMarkerView;

		[SerializeField]
		private AssetReferenceT<RealmSectorMarkerView> _sectorMarkerView;

		[SerializeField]
		private AssetReferenceT<RealmLocationMarkerView> _locationMarkerView;

		[SerializeField]
		private AssetReferenceT<RealmHomeMarkerView> _homeMarkerView;

		[field: SerializeField]
		public KeyboardMouseRealmScreenContent KeyboardMouse { get; private set; }

		[field: SerializeField]
		public TouchRealmScreenContent Touch { get; private set; }

		[field: SerializeField]
		public RealmLocalizationKeys LocalizationKeys { get; private set; }

		[field: SerializeField]
		public SettlementBuildingViewDescriptions SettlementBuildingViewDescriptions { get; private set; }

		[field: SerializeField]
		public RealmGridViewDescriptions RealmGridViewDescriptions { get; private set; }

		public SceneContent<RealmScreenView> Scene { get; private set; }

		public NotInstantiateLoadedContent<VolumeProfile> VolumeProfile { get; private set; }

		public SoundBankContent RealmBankContent { get; private set; }

		public PooledLoadedComponentContent<RealmAdditionalMarkersView> MembersMarkerView { get; private set; }

		public PooledLoadedComponentContent<RealmSectorMarkerView> SectorMarkerView { get; private set; }

		public PooledLoadedComponentContent<RealmLocationMarkerView> LocationMarkerView { get; private set; }

		public PooledLoadedComponentContent<RealmHomeMarkerView> HomeMarkerView { get; private set; }

		[field: SerializeField]
		public SettlementNameViewDescription SettlementNameViewDescription { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
