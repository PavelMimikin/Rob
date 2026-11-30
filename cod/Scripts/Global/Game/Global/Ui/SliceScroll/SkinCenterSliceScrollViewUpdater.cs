using System.Collections.Generic;
using Content;
using Core;
using Core.Updater;
using Game.Global.SkinCenter.Context;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;

namespace Game.Global.UI.SliceScroll
{
	public class SkinCenterSliceScrollViewUpdater : IUpdater
	{
		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly VerticalSliceScrollViewUpdater<SkinCenterItemView, ISkinCenterItemContext> _sliceScrollViewUpdater;

		public SkinCenterSliceScrollViewUpdater(SkinCenterSceneModel skinCenterSceneModel, List<ISkinCenterItemContext> itemModels, SliceScrollView view, IComponentInstantiateContent<SkinCenterItemView> itemsInstantiateContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateView(SkinCenterItemView itemView, ISkinCenterItemContext model)
		{
		}

		private void ClearView(SkinCenterItemView itemView)
		{
		}
	}
}
