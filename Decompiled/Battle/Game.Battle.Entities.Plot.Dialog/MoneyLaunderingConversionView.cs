using System;
using Game.Battle.Inventory;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Entities.Plot.Dialog;

[Serializable]
public class MoneyLaunderingConversionView
{
	private enum MaxDirtyCashEnum
	{
		NotMax,
		Max
	}

	private enum DirtyMoneyPanelEnum
	{
		HaveMoney,
		Empty
	}

	[SerializeField]
	private TextLabel<Money> _dirtyCashLabel;

	[SerializeField]
	private SlicedFilledImage _progressBar;

	[SerializeField]
	private TextLabel<string> _timerLabel;

	[SerializeField]
	private EnumStateElement<MaxDirtyCashEnum> _maxDirtyCashState;

	[SerializeField]
	private EnumStateElement<DirtyMoneyPanelEnum> _dirtyMoneyPanel;

	[field: SerializeField]
	public GameObject ConversationNowObject { get; set; }

	[field: SerializeField]
	public DropAreaView MoneyDrop { get; private set; }

	[field: SerializeField]
	public DragShadowView DropShadowView { get; private set; }

	[field: SerializeField]
	public CompositeButtonView StartConversionButton { get; private set; }

	[field: SerializeField]
	public CompositeButtonView StopConversionButton { get; private set; }

	public void SetDirtyAmount(int amount, int maxAmount)
	{
	}

	public void SetLaunderingStepProgress(float progress)
	{
	}

	public void SetTimer(string text)
	{
	}
}
