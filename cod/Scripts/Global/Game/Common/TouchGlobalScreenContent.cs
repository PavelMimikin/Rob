using Content.ContentWrappers;
using Game.Global.Clan.ClanDialog;
using Game.Global.Clan.ClanInvitePopup;
using Game.Global.Clan.ClanSearch;
using Game.Global.Clan.ClanSettings;
using Game.Global.Clan.RankDialog;
using Game.Global.Party.Dialog;
using Game.Global.Reputation;
using Game.Global.Settings;
using Game.Global.SettingsDialog.Views;
using Game.Global.UI.SideMenu.Dialog.View;
using Game.Global.UI.SkinCenter;

namespace Game.Common
{
	public class TouchGlobalScreenContent : InputDeviceGlobalScreenContent
	{
		public LoadedComponentContent<TouchSettingsDialogView> SettingsDialogView { get; private set; }

		public LoadedComponentContent<TouchSettingsSoundTabView> SettingsDialogSoundTabView { get; private set; }

		public LoadedComponentContent<TouchSettingsSocialTabView> SettingsDialogSocialTabView { get; private set; }

		public LoadedComponentContent<TouchSettingsOtherTabView> SettingsDialogOtherTabView { get; private set; }

		public CachedLoadedComponentContent<TouchPartyManagerDialogView> PartyManagerDialogueView { get; private set; }

		public CachedLoadedComponentContent<ClanDialogView> ClanDialogView { get; private set; }

		public CachedLoadedComponentContent<TouchClanSettingsDialogView> ClanSettingsDialogView { get; private set; }

		public CachedLoadedComponentContent<TouchClanSearchDialogView> ClanSearchDialogView { get; private set; }

		public CachedLoadedComponentContent<ClanRankDialogView> ClanRankDialogView { get; private set; }

		public CachedLoadedComponentContent<ClanInvitePopupView> ClanInvitePopupView { get; private set; }

		public CachedLoadedComponentContent<TouchSkinCenterDialogView> SkinCenterDialogView { get; private set; }

		public CachedLoadedComponentContent<TouchReputationDialogView> ReputationDialogView { get; private set; }

		public CachedLoadedComponentContent<SideMenuDialogView> SideMenuDialogView { get; private set; }

		protected override void InnerOnAfterDeserialize()
		{
		}
	}
}
