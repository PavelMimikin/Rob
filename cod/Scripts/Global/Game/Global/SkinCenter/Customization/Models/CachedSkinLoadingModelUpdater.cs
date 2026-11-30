using System;
using System.Collections.Generic;
using Content.ContentWrappers;
using Core;
using Core.Updater;

namespace Game.Global.SkinCenter.Customization.Models
{
	public class CachedSkinLoadingModelUpdater<T> : IUpdater
	{
		private readonly SkinLoadingModel<T> _loadingModel;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private readonly HashSet<ILoadedContent> _loadedContents;

		private readonly Func<T> _getCurrentId;

		private readonly Func<T, IEnumerable<ILoadedContent>> _getContent;

		private readonly T _emptyId;

		private readonly EqualityComparer<T> _comparer;

		private readonly List<LoadedContentScope> _finishedScopes;

		private LoadedContentScope _pendingScope;

		public CachedSkinLoadingModelUpdater(SkinLoadingModel<T> loadingModel, ScopesLoadingModel scopesLoadingModel, HashSet<ILoadedContent> loadedContents, Func<T> getCurrentId, Func<T, IEnumerable<ILoadedContent>> getContent, T emptyId, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void StartLoading(T current)
		{
		}

		private void FinishLoading()
		{
		}
	}
}
