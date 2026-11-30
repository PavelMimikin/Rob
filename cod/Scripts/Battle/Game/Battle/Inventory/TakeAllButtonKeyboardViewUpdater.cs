using System;
using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Global.Inventory.Reveal.Models;
using JetBrains.Annotations;
using UI;
using UnityEngine.InputSystem;

namespace Game.Battle.Inventory
{
	public class TakeAllButtonKeyboardViewUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public TakeAllButtonKeyboardViewUpdater Init(BusySlotsModel busySlotsModel, InputAction action, HoldPointerButtonView holdPointerButtonView, CompositeButtonView compositeButtonView, IRevealContainerModel revealContainerModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable, [CanBeNull] Func<bool> isCorrectTab)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
