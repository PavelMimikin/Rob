using System.Collections.Generic;
using Game.Battle.Inputs;
using Game.Global.PopupNotificationDialog;
using Game.Global.UI.Tooltip;
using Game.Realm.BuySettlement;
using Game.Realm.ConquestSector.Model;
using Game.Realm.Detail;
using Game.Realm.Map.Camera;
using Game.Realm.Map.HomeMarker;
using Game.Realm.Map.InfoPanel.Model;
using Game.Realm.Map.Ownership;
using Game.Realm.Map.Selection;
using JetBrains.Annotations;
using Models.References;
using Models.References.Realm;

namespace Game.Realm;

public class RealmModel
{
	public RealmSelection Selection { get; set; }

	public RealmSelection QuickAccessSelection { get; set; }

	public RealmSelection HoverSelection { get; set; }

	public RealmSelection AttentionSelection { get; set; }

	public bool IsAttentionMarkerHighlighted { get; set; }

	[CanBeNull]
	public RealmSelection NearestCameraSelection { get; set; }

	public InputModel OpenSideMenuDialogInputModel { get; }

	public InputModel OpenClanShowdownInputModel { get; }

	public InputModel OpenChatInputModel { get; }

	public RealmSelection TriggerSelection { get; set; }

	public bool IsTriggeredByQuickAccess { get; set; }

	public MapCameraModel MapCameraModel { get; }

	public InfoPanelDialogModel InfoPanelDialogModel { get; }

	public TooltipModel TooltipModel { get; }

	public BuySettlementDialogModel BuySettlementDialogModel { get; }

	public ConquestSectorDialogModel ConquestSectorDialogModel { get; }

	public IconNotificationModel TaxesIconNotificationModel { get; }

	public ConfiscationPopupModel ConfiscationPopupModel { get; }

	public RealmMapOwnershipChangesModel OwnershipChangesModel { get; }

	public RealmMapMarkersModel MarkersModel { get; }

	public HashSet<SectorDescription> BurnedSectors { get; }

	public HashSet<(SectorDescription Sector, SettlementDescription Settlement)> BurnedSettlements { get; }

	public RealmDetailModel GlobalRealmDetailModel { get; }
}
