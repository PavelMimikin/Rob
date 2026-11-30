using System;
using Core.Pool;
using Core.Updater;

namespace UI
{
	public class RadioGroupInputUpdater : UpdaterPoolItem, IUpdater
	{
		private RadioGroupView _view;

		private Action<int> _onClick;

		public RadioGroupInputUpdater Init(RadioGroupView view, Action<int> onClick)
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
