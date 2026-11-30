using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Markers.Markers3D;
using Game.Common;
using Game.Global;
using Inputs;
using Models.Models.InteractRaycast;
using UnityEngine;

namespace Game.Battle.Entities.Player.Talks.Updaters
{
	public class TalkDialogUpdater : IUpdater
	{
		private readonly Markers3DModel _markers3DModel;

		private readonly TalkDialogView _view;

		private readonly List<IUpdater> _updaters;

		public TalkDialogUpdater(GlobalModel globalModel, BattleModel battleModel, InputActions inputActions, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, Transform dialogContainer, InputHandlersManager inputHandlersManager, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void PrepareTalkVisual()
		{
		}

		private void RevertTalkVisual()
		{
		}
	}
}
