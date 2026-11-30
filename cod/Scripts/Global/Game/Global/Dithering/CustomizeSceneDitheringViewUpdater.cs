using System;
using Core;
using Core.Updater;

namespace Game.Global.Dithering
{
	public class CustomizeSceneDitheringViewUpdater : IUpdater
	{
		private readonly DitheringModel _ditheringModel;

		private readonly Func<IDitheringView> _getDitheringView;

		private IDitheringView _oldDitheringView;

		public CustomizeSceneDitheringViewUpdater(DitheringModel ditheringModel, Func<IDitheringView> getDitheringView, IRegisterDisposable registerDisposable, bool needRegisterDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
