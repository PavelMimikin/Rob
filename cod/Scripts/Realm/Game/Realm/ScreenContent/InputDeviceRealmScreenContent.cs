using Content.ContentWrappers;
using Game.Global.Clan.ProtectionSchedule;
using Game.Realm.BuySettlement;
using Game.Realm.ConquestSector.View;
using Game.Realm.Map.Camera;
using Game.Realm.Map.InfoPanel;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Realm.ScreenContent
{
	public abstract class InputDeviceRealmScreenContent : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReference _topRealmUiView;

		[SerializeField]
		private AssetReference _realmInfoPanelGlobalMapView;

		[SerializeField]
		private AssetReference _buySettlementDialogView;

		[SerializeField]
		private AssetReference _conquestSectorDialogView;

		[SerializeField]
		private AssetReference _conquestCentralSectorDialogView;

		[SerializeField]
		private AssetReference _protectionScheduleTimePanelView;

		[field: SerializeField]
		public MapCameraSettingsViewDescription MapCameraSettingsViewDescription { get; private set; }

		public CachedLoadedComponentContent<TopRealmUiView> TopRealmUiView { get; private set; }

		public CachedLoadedComponentContent<RealmInfoPanelDialogView> RealmInfoPanelView { get; private set; }

		public CachedLoadedComponentContent<BuySettlementView> BuySettlementView { get; private set; }

		public CachedLoadedComponentContent<ConquestSectorDialogView> ConquestSectorDialogView { get; private set; }

		public CachedLoadedComponentContent<ConquestSectorDialogView> ConquestCentralSectorDialogView { get; private set; }

		public PooledLoadedComponentContent<ProtectionScheduleTimePanelView> ProtectionScheduleTimePanelView { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		protected virtual void InnerOnAfterDeserialize()
		{
		}
	}
}
