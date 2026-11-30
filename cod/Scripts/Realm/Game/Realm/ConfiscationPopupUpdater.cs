using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Inputs;
using UnityEngine;

namespace Game.Realm
{
	public class ConfiscationPopupUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public ConfiscationPopupUpdater(RealmModel realmModel, GlobalModel globalModel, RealmScreenContent realmScreenContent, GlobalScreenContent globalScreenContent, Transform dialogContainer, InputActions inputActions, InputHandlersManager inputHandlersManager, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
