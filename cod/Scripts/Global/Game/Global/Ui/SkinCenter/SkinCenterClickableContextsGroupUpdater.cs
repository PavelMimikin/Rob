using System;
using System.Collections.Generic;
using Core.Updater;
using Game.Global.SkinCenter.Context;
using Game.Shared.Models;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterClickableContextsGroupUpdater : IUpdater
	{
		private readonly List<SkinCenterItemsGroupModel> _groupModels;

		private readonly Action<ISkinCenterItemContext> _onItemClicked;

		private readonly GlobalUISoundModel _uiSoundModel;

		public SkinCenterClickableContextsGroupUpdater(List<SkinCenterItemsGroupModel> groupModels, Action<ISkinCenterItemContext> onItemClicked)
		{
		}

		public void Update()
		{
		}
	}
}
