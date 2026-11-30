using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core.Updater;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterResetScrollViewUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		[TupleElementNames(new string[] { "sizeDelta", "normalizedPosition" })]
		private readonly Dictionary<SkinCenterTab, ValueTuple<Vector2, float>> _cachedScrollNormalizedPositions;

		private readonly ScrollRect _scrollView;

		private readonly GameObject _scrollGameObject;

		private SkinCenterTab _lastTab;

		private bool _needReset;

		public SkinCenterResetScrollViewUpdater(SkinCenterDialogModel dialogModel, [TupleElementNames(new string[] { "sizeDelta", "normalizedPosition" })] Dictionary<SkinCenterTab, ValueTuple<Vector2, float>> cachedScrollNormalizedPositions, ScrollRect scrollView)
		{
		}

		public void Update()
		{
		}

		private void ResetScroll()
		{
		}
	}
}
