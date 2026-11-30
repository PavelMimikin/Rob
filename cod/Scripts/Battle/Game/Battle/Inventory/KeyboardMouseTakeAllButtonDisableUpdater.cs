using System;
using Core.Pool;
using Core.Updater;
using Game.Global.Inventory.Reveal.Models;
using JetBrains.Annotations;
using UI;

namespace Game.Battle.Inventory
{
	public class KeyboardMouseTakeAllButtonDisableUpdater : UpdaterPoolItem, IUpdater
	{
		private static readonly Func<bool> _emptyFunc;

		private BusySlotsModel _busySlotsModel;

		private HoldPointerButtonView _takeAllButton;

		private IRevealContainerModel _revealContainerModel;

		private CompositeButtonView _takeAllCompositeButton;

		private Func<bool> _isCorrectTab;

		private bool _isEnabled;

		public KeyboardMouseTakeAllButtonDisableUpdater Init(BusySlotsModel busySlotsModel, HoldPointerButtonView takeAllButton, IRevealContainerModel revealContainerModel, CompositeButtonView takeAllCompositeButton, [CanBeNull] Func<bool> isCorrectTab)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void SetEnabled(bool isEnabled)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
