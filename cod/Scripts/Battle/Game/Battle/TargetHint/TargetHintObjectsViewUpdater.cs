using System.Collections.Generic;
using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Targets;
using Inputs;
using UnityEngine;

namespace Game.Battle.TargetHint
{
	public class TargetHintObjectsViewUpdater : IUpdater
	{
		private readonly TargetHintObjectsModel _targetHintObjectsModel;

		private readonly RectTransform _rectCanvas;

		private readonly RectTransform _parent;

		private readonly PooledLoadedComponentContent<TargetHintMarkerView> _template;

		private readonly TargetHintViewDescription _platformHintViewDescription;

		private readonly Dictionary<ITargetObject, IDisposableContent<TargetHintMarkerView>> _viewContents;

		public TargetHintObjectsViewUpdater(TargetHintObjectsModel targetHintObjectsModel, DeviceModel deviceModel, BattleScreenContent battleScreenContent, RectTransform rectCanvas, RectTransform parent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void RemoveHints()
		{
		}

		private void CreateHints()
		{
		}

		private void UpdateView()
		{
		}
	}
}
