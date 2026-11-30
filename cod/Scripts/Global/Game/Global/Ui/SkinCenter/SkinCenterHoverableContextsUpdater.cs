using System;
using Core.Updater;
using Game.Global.SkinCenter.Context;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterHoverableContextsUpdater : IUpdater
	{
		private readonly SkinCenterContextsModel _contextsModel;

		private readonly Action<ISkinCenterHoverContext> _onBeginHover;

		public SkinCenterHoverableContextsUpdater(SkinCenterContextsModel contextsModel, Action<ISkinCenterHoverContext> onBeginHover)
		{
		}

		public void Update()
		{
		}

		private void UpdateContext(ISkinCenterHoverContext context)
		{
		}
	}
}
