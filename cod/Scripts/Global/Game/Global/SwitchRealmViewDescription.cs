using Content.ContentWrappers;
using Game.Global.ScheduleTooltip;
using Kefir.InspectorAttributes;
using UI;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Global
{
	public class SwitchRealmViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReferenceT<GameObject> _keyboardRealmEntryView;

		[SerializeField]
		private AssetReferenceT<GameObject> _touchRealmEntryView;

		[SerializeField]
		private AssetReferenceT<GameObject> _keyboardSwitchRealmDialogView;

		[SerializeField]
		private AssetReferenceT<GameObject> _touchSwitchRealmDialogView;

		[SerializeField]
		private AssetReferenceT<GameObject> _keyboardScheduleTooltipTimeView;

		[SerializeField]
		private AssetReferenceT<GameObject> _touchScheduleTooltipTimeView;

		[SerializeField]
		private AssetReferenceT<GameObject> _keyboardFriendsTooltipLineView;

		[SerializeField]
		private AssetReferenceT<GameObject> _touchFriendsTooltipLineView;

		[field: Space]
		[field: SerializeField]
		public SwitchRealmLocalization SwitchRealmLocalization { get; private set; }

		[field: SerializeField]
		public RealmNamesViewDescription RealmNamesViewDescription { get; private set; }

		[field: SerializeField]
		public RegionNamesViewDescription RegionNamesViewDescription { get; private set; }

		[field: SerializeField]
		[field: TimestampToDateTime]
		public int TimeRealmOldThreshold { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float LowRealmOccupancyPercent { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float MediumRealmOccupancyPercent { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Количество Realm'ов которые будут отображены как рекомендуемые", null)]
		public int RecommendedRealmsCount { get; private set; }

		[field: SerializeField]
		public bool IsFakeRealmSizeEnabled { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Размер Realm'а, который показывается в списке вместо реального лимита игроков, если включён IsFakeRealmSizeEnabled", null)]
		public int FakeRealmSize { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Сколько ников друзей показывается в тултипе +N", null)]
		public int FriendsTooltipNicknamesCount { get; private set; }

		public PooledLoadedComponentContent<RealmEntryView> KeyboardRealmEntryView { get; private set; }

		public PooledLoadedComponentContent<RealmEntryView> TouchRealmEntryView { get; private set; }

		public LoadedComponentContent<KeyboardSwitchRealmDialogView> KeyboardSwitchRealmDialogView { get; private set; }

		public LoadedComponentContent<TouchSwitchRealmDialogView> TouchSwitchRealmDialogView { get; private set; }

		public PooledLoadedComponentContent<RealmScheduleTimeView> KeyboardScheduleTooltipTimeView { get; private set; }

		public PooledLoadedComponentContent<RealmScheduleTimeView> TouchScheduleTooltipTimeView { get; private set; }

		public PooledLoadedComponentContent<SwitchRealmFriendsTooltipLineView> KeyboardFriendsTooltipLineView { get; private set; }

		public PooledLoadedComponentContent<SwitchRealmFriendsTooltipLineView> TouchFriendsTooltipLineView { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
