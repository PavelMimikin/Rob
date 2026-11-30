using System;
using System.Collections.Generic;
using Content.ContentWrappers;
using Core;
using Core.Updater;

namespace Game.Global.SkinCenter.Customization.Models
{
	public class SkinLoadingModelUpdater<T> : IUpdater
	{
		private readonly SkinLoadingModel<T> _loadingModel;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private readonly Func<T> _getCurrentId;

		private readonly Func<T, ILoadedContentScope> _getScope;

		private readonly T _emptyId;

		private readonly EqualityComparer<T> _comparer;

		private ILoadedContentScope _lastScope;

		private T _lastId;

		public SkinLoadingModelUpdater(SkinLoadingModel<T> loadingModel, ScopesLoadingModel scopesLoadingModel, Func<T> getCurrentId, Func<T, ILoadedContentScope> getScope, T emptyId, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
