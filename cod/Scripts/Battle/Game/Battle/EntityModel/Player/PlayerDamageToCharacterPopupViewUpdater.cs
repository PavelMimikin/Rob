using System.Collections.Generic;
using ClientCore.Time;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Entities.Player.Models;
using Game.Battle.EntityModel.Player.Shoot;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerDamageToCharacterPopupViewUpdater : IUpdater
	{
		private readonly Camera _camera;

		private readonly RectTransform _popupParent;

		private readonly RectTransform _rectCanvas;

		private readonly IComponentInstantiateContent<DamagePopupView> _template;

		private readonly TimeModel _time;

		private readonly PopupDamageModel _popupDamageModel;

		private readonly LocalizedString _immuneShotLocalized;

		private readonly Dictionary<int, IDisposableContent<DamagePopupView>> _activePopups;

		public PlayerDamageToCharacterPopupViewUpdater(Camera camera, RectTransform popupParent, RectTransform rootCanvas, IComponentInstantiateContent<DamagePopupView> template, IRegisterDisposable registerDisposable, TimeModel time, PopupDamageModel popupDamageModel, HudLocalization hudLocalization)
		{
		}

		public void Update()
		{
		}
	}
}
