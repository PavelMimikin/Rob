using Game.MainMenu.BattlePass;
using Game.MainMenu.EditNickname;
using Game.MainMenu.ShopPacks;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.MainMenu
{
	public class MainMenuDialogView : MonoBehaviour
	{
		public enum PlayButtonState
		{
			Play = 0,
			Loading = 1
		}

		[field: SerializeField]
		public ClickButtonView[] CloseButtons { get; private set; }

		[field: SerializeField]
		public ClickButtonView PlayButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView ReputationButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView SkinCenterButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView SettingsButton { get; private set; }

		[field: SerializeField]
		public EditNicknameView EditNickname { get; private set; }

		[field: SerializeField]
		public ClickButtonView AnnounceButton { get; private set; }

		[field: SerializeField]
		public MainMenuBattlePassWidgetView BattlePassWidget { get; private set; }

		[field: SerializeField]
		public MainMenuShopPacksWidgetView ShopPacksWidget { get; private set; }

		[field: SerializeField]
		public Graphic RealmFootnoteView { get; private set; }

		[field: SerializeField]
		public TextLabel<long> RealmTimerFootnoteLabel { get; private set; }

		[field: SerializeField]
		public ClickButtonView TelegramCommunity { get; private set; }

		[field: SerializeField]
		public ClickButtonView DiscordCommunity { get; private set; }
	}
}
