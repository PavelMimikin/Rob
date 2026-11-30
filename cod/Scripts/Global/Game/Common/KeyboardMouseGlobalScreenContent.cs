using Content.ContentWrappers;
using Game.Global.Clan.ClanDialog;
using Game.Global.Clan.ClanInvitePopup;
using Game.Global.Clan.ClanSearch;
using Game.Global.Clan.ClanSettings;
using Game.Global.Clan.RankDialog;
using Game.Global.Party.Dialog;
using Game.Global.Reputation;
using Game.Global.SettingsDialog.Views;
using Game.Global.UI.SideMenu.Dialog.View;
using Game.Global.UI.SkinCenter;

namespace Game.Common
{
	public class KeyboardMouseGlobalScreenContent : InputDeviceGlobalScreenContent
	{
		public LoadedComponentContent<KeyboardMouseSettingsView> SettingsDialogView { get; private set; }

		public LoadedComponentContent<KeyboardMouseSettingsSoundTabView> SettingsDialogSoundTabView { get; private set; }

		public LoadedComponentContent<KeyboardMouseSettingsControlsTabView> SettingsDialogControlsTabView { get; private set; }

		public LoadedComponentContent<KeyboardMouseSettingsSocialTabView> SettingsDialogSocialTabView { get; private set; }

		public LoadedComponentContent<KeyboardMouseSettingsOtherTabView> SettingsDialogOtherTabView { get; private set; }

		public CachedLoadedComponentContent<KeyboardMousePartyManagerDialogView> PartyManagerDialogueView { get; private set; }

		public PooledLoadedComponentContent<PartyFriendLineView> PartyFriendLineView { get; private set; }

		public CachedLoadedComponentContent<KeyboardClanDialogView> ClanDialogView { get; private set; }

		public CachedLoadedComponentContent<KeyboardMouseClanSettingsDialogView> ClanSettingsDialogView { get; private set; }

		public CachedLoadedComponentContent<KeyboardMouseClanSearchDialogView> ClanSearchDialogView { get; private set; }

		public CachedLoadedComponentContent<KeyboardMouseClanRankDialogView> ClanRankDialogView { get; private set; }

		public CachedLoadedComponentContent<KeyboardMouseClanInvitePopupView> ClanInvitePopupView { get; private set; }

		public CachedLoadedComponentContent<KeyboardSkinCenterDialogView> SkinCenterDialogView { get; private set; }

		public CachedLoadedComponentContent<KeyboardMouseReputationDialogView> ReputationDialogView { get; private set; }

		public CachedLoadedComponentContent<KeyboardSideMenuDialogView> SideMenuDialogView { get; private set; }

		protected override void InnerOnAfterDeserialize()
		{
		}
	}
}
