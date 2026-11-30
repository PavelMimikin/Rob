using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using UnityEngine;

namespace Game.Global.UI.SliceScroll
{
	public class VerticalSliceScrollViewUpdater<TItemView, TModel> : IUpdater where TItemView : Component
	{
		[CompilerGenerated]
		private readonly List<IDisposableContent<TItemView>> _003CViewsContent_003Ek__BackingField;

		private readonly RectTransform _gridRectTransform;

		private readonly List<TModel> _models;

		private readonly SliceScrollView _sliceScrollView;

		private readonly IComponentInstantiateContent<TItemView> _itemsInstantiateContent;

		private readonly Action<TItemView, TModel> _updateView;

		private readonly Action<TItemView> _clearView;

		private int _modelsCount;

		private Vector2 _cellSize;

		private Vector2 _cellSpacing;

		private int _ySliceIndex;

		private Vector2Int _slicedCellsCount;

		public List<IDisposableContent<TItemView>> ViewsContent
		{
			[CompilerGenerated]
			get
			{
				return _003CViewsContent_003Ek__BackingField;
			}
		}

		public VerticalSliceScrollViewUpdater(List<TModel> models, SliceScrollView sliceScrollView, IComponentInstantiateContent<TItemView> itemsInstantiateContent, Action<TItemView, TModel> updateView, Action<TItemView> clearView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateSlicedCellsCount()
		{
		}

		private void UpdateSliceYIndex()
		{
		}

		private void UpdateContentViewSizeDelta()
		{
		}

		private void GenerateOrDisposeItemViews()
		{
		}

		private void UpdateGridViewAnchoredPosition()
		{
		}

		private void PutModelsIntoItemViews()
		{
		}
	}
}
