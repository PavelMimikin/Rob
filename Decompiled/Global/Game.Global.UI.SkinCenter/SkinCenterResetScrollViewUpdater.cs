using System.Collections.Generic;
using Core.Updater;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.UI.SkinCenter;

public class SkinCenterResetScrollViewUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel;

	private readonly Dictionary<SkinCenterTab, (Vector2 sizeDelta, float normalizedPosition)> _cachedScrollNormalizedPositions;

	private readonly ScrollRect _scrollView;

	private readonly GameObject _scrollGameObject;

	private SkinCenterTab _lastTab;

	private bool _needReset;

	public SkinCenterResetScrollViewUpdater(SkinCenterDialogModel dialogModel, Dictionary<SkinCenterTab, (Vector2 sizeDelta, float normalizedPosition)> cachedScrollNormalizedPositions, ScrollRect scrollView)
	{
	}

	public void Update()
	{
	}

	private void ResetScroll()
	{
	}
}
