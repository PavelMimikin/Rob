using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.SkinCenter.Context;
using UnityEngine;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterFillIColorsUpdater : IUpdater
	{
		private readonly SkinCenterContextsModel _contextsModel;

		private readonly RectTransform _primaryColorContainer;

		private readonly RectTransform _secondaryColorContainer;

		private readonly RectTransform _thirdColorContainer;

		private readonly IComponentInstantiateContent<SkinCenterColorView> _colorContent;

		private readonly List<IDisposableContent<SkinCenterColorView>> _primaryContents;

		private readonly List<IDisposableContent<SkinCenterColorView>> _secondaryContents;

		private readonly List<IDisposableContent<SkinCenterColorView>> _thirdContents;

		public SkinCenterFillIColorsUpdater(SkinCenterContextsModel contextsModel, RectTransform primaryColorContainer, RectTransform secondaryColorContainer, RectTransform thirdColorContainer, IComponentInstantiateContent<SkinCenterColorView> colorContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateContents(List<ISkinCenterColorContext> colorContexts, List<IDisposableContent<SkinCenterColorView>> contents, RectTransform container)
		{
		}

		private void UpdateByItemContext(SkinCenterColorView view, ISkinCenterColorContext itemContext)
		{
		}
	}
}
