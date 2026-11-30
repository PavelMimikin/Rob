using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.Ui;
using Game.Shared.Models;
using Game.Steam;

namespace Game.Global
{
	public class SwitchRealmFriendsTooltipUpdater : IUpdater
	{
		private static readonly TooltipPositionSettings _positionSettings;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly SwitchRealmFriendsTooltipModel _tooltipModel;

		private readonly SwitchRealmFriendsTooltipView _tooltipView;

		private readonly IComponentInstantiateContent<SwitchRealmFriendsTooltipLineView> _tooltipLineContent;

		private readonly SwitchRealmViewDescription _switchRealmViewDescription;

		private readonly List<IDisposableContent<SwitchRealmFriendsTooltipLineView>> _linesContent;

		private int _version;

		private bool _isOpened;

		public SwitchRealmFriendsTooltipUpdater(SwitchRealmFriendsTooltipModel tooltipModel, GlobalUISoundModel uiSoundModel, SwitchRealmFriendsTooltipView tooltipView, IComponentInstantiateContent<SwitchRealmFriendsTooltipLineView> tooltipLineContent, SwitchRealmViewDescription switchRealmViewDescription, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void ClearLines()
		{
		}

		private void PopulateLines()
		{
		}

		private void AddLine(SteamFriend friend)
		{
		}

		private void UpdatePosition()
		{
		}
	}
}
