using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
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

namespace Game.Realm
{
	public class RealmModel
	{
		[CompilerGenerated]
		private readonly InputModel _003COpenSideMenuDialogInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenClanShowdownInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenChatInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MapCameraModel _003CMapCameraModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InfoPanelDialogModel _003CInfoPanelDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TooltipModel _003CTooltipModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuySettlementDialogModel _003CBuySettlementDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ConquestSectorDialogModel _003CConquestSectorDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IconNotificationModel _003CTaxesIconNotificationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ConfiscationPopupModel _003CConfiscationPopupModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmMapOwnershipChangesModel _003COwnershipChangesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmMapMarkersModel _003CMarkersModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<SectorDescription> _003CBurnedSectors_003Ek__BackingField;

		[TupleElementNames(new string[] { "Sector", "Settlement" })]
		[CompilerGenerated]
		private readonly HashSet<ValueTuple<SectorDescription, SettlementDescription>> _003CBurnedSettlements_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmDetailModel _003CGlobalRealmDetailModel_003Ek__BackingField;

		public RealmSelection Selection { get; set; }

		public RealmSelection QuickAccessSelection { get; set; }

		public RealmSelection HoverSelection { get; set; }

		public RealmSelection AttentionSelection { get; set; }

		public bool IsAttentionMarkerHighlighted { get; set; }

		[CanBeNull]
		public RealmSelection NearestCameraSelection { get; set; }

		public InputModel OpenSideMenuDialogInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenSideMenuDialogInputModel_003Ek__BackingField;
			}
		}

		public InputModel OpenClanShowdownInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenClanShowdownInputModel_003Ek__BackingField;
			}
		}

		public InputModel OpenChatInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenChatInputModel_003Ek__BackingField;
			}
		}

		public RealmSelection TriggerSelection { get; set; }

		public bool IsTriggeredByQuickAccess { get; set; }

		public MapCameraModel MapCameraModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMapCameraModel_003Ek__BackingField;
			}
		}

		public InfoPanelDialogModel InfoPanelDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInfoPanelDialogModel_003Ek__BackingField;
			}
		}

		public TooltipModel TooltipModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTooltipModel_003Ek__BackingField;
			}
		}

		public BuySettlementDialogModel BuySettlementDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBuySettlementDialogModel_003Ek__BackingField;
			}
		}

		public ConquestSectorDialogModel ConquestSectorDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CConquestSectorDialogModel_003Ek__BackingField;
			}
		}

		public IconNotificationModel TaxesIconNotificationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTaxesIconNotificationModel_003Ek__BackingField;
			}
		}

		public ConfiscationPopupModel ConfiscationPopupModel
		{
			[CompilerGenerated]
			get
			{
				return _003CConfiscationPopupModel_003Ek__BackingField;
			}
		}

		public RealmMapOwnershipChangesModel OwnershipChangesModel
		{
			[CompilerGenerated]
			get
			{
				return _003COwnershipChangesModel_003Ek__BackingField;
			}
		}

		public RealmMapMarkersModel MarkersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMarkersModel_003Ek__BackingField;
			}
		}

		public HashSet<SectorDescription> BurnedSectors
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnedSectors_003Ek__BackingField;
			}
		}

		[TupleElementNames(new string[] { "Sector", "Settlement" })]
		public HashSet<ValueTuple<SectorDescription, SettlementDescription>> BurnedSettlements
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnedSettlements_003Ek__BackingField;
			}
		}

		public RealmDetailModel GlobalRealmDetailModel
		{
			[CompilerGenerated]
			get
			{
				return _003CGlobalRealmDetailModel_003Ek__BackingField;
			}
		}
	}
}
