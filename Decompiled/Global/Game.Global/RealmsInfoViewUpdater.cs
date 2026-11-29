using System;
using System.Collections.Generic;
using Content;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.UI.SliceScroll;
using Game.Steam;
using Game.UI;

namespace Game.Global;

public class RealmsInfoViewUpdater : IUpdater
{
	private readonly struct RealmEntryBinding(RealmEntry entry, List<IUpdater> updaters, IRegisterDisposable disposable)
	{
		public readonly RealmEntry Entry = null;

		public readonly List<IUpdater> Updaters = null;

		public readonly IRegisterDisposable Disposable = null;
	}

	private readonly RealmsInfoModel _realmsInfoModel;

	private readonly RegionRealms _regionRealms;

	private readonly SwitchRealmDialogModel _switchRealmDialog;

	private readonly ClickableItemsModel<RealmEntry> _realmEntriesClickableItems;

	private readonly ClickableItemsModel<RealmEntry> _toolTipRealmEntriesClickableItems;

	private readonly PointerItemsModel<SteamFriend> _friendTooltipItems;

	private readonly PointerItemsModel<List<SteamFriend>> _moreFriendsTooltipItems;

	private readonly SwitchRealmDialogView _dialogView;

	private readonly Dictionary<RealmEntryView, RealmEntryBinding> _bindings;

	private readonly VerticalSliceScrollViewUpdater<RealmEntryView, RealmEntry> _sliceScrollViewUpdater;

	private readonly INow _now;

	private readonly RealmNamesViewDescription _realmNamesViewDescription;

	private readonly SwitchRealmViewDescription _switchRealmViewDescription;

	private readonly GlobalModel _globalModel;

	private readonly GlobalScreenContent _globalScreenContent;

	private readonly UpdaterPool _updaterPool;

	private readonly List<RealmEntry> _dataCache;

	private readonly HashSet<RealmEntry> _recommendedRealms;

	private readonly List<RealmEntry> _recommendedCandidatesBuffer;

	private readonly Comparison<RealmEntry> _realmsComparison;

	private readonly ISteamAdapter _steamAdapter;

	private long _sortedCacheUpdateTs;

	private int _friendsVersion;

	private bool _isFriendsOnly;

	public RealmsInfoViewUpdater(RealmsInfoModel realmsInfoModel, SwitchRealmDialogModel switchRealmDialog, ClickableItemsModel<RealmEntry> realmEntriesClickableItems, ClickableItemsModel<RealmEntry> toolTipRealmEntriesClickableItems, PointerItemsModel<SteamFriend> friendTooltipItems, PointerItemsModel<List<SteamFriend>> moreFriendsTooltipItems, SwitchRealmDialogView dialogView, IComponentInstantiateContent<RealmEntryView> realmEntryTemplate, IRegisterDisposable disposable, INow now, SwitchRealmViewDescription switchRealmViewDescription, GlobalModel globalModel, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool)
	{
	}

	public void Update()
	{
	}

	private void StretchCellToViewportWidth()
	{
	}

	private bool UpdateCache()
	{
		return false;
	}

	private bool IsSearchResultCached()
	{
		return false;
	}

	private int CompareRealms(RealmEntry left, RealmEntry right)
	{
		return 0;
	}

	private static bool IsFull(RealmEntry realm)
	{
		return false;
	}

	private void CalculateRecommendedRealms()
	{
	}

	private void RemoveRealmsWithoutFriends()
	{
	}

	private bool HasRealmFriends(RealmEntry realm)
	{
		return false;
	}

	private void ClearViews()
	{
	}

	private void DisposeBindings()
	{
	}

	private void UpdateEntryView(RealmEntryView view, RealmEntry entry)
	{
	}

	private void ClearEntryView(RealmEntryView view)
	{
	}

	private RealmEntryBinding Bind(RealmEntryView view, RealmEntry entry, List<IUpdater> updaters)
	{
		return default;
	}

	private void SelectRealm(RealmEntry previousSelected)
	{
	}

	private void UpdateRealmListState()
	{
	}
}
