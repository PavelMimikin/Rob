using System;
using System.Collections.Generic;
using Core.Updater;
using Game.Global.SkinCenter.Context;
using Game.Shared.Models;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterClickableContextsUpdater<T> : IUpdater where T : ISkinCenterSelectableContext
	{
		private readonly List<T> _contextsModel;

		private readonly Action<T> _onItemClicked;

		private readonly GlobalUISoundModel _uiSoundModel;

		public SkinCenterClickableContextsUpdater(List<T> contextsModel, Action<T> onItemClicked)
		{
		}

		public void Update()
		{
		}
	}
}
