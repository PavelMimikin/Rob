using System;
using Core.Pool;
using Core.Updater;
using UnityEngine.Localization;

namespace UI
{
	public class RadioGroupViewUpdater : UpdaterPoolItem, IUpdater
	{
		private RadioGroupView _view;

		private Func<int> _getValue;

		private int _togglesCount;

		public RadioGroupViewUpdater Init(RadioGroupView view, LocalizedString[] labels, Func<int> getValue)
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
