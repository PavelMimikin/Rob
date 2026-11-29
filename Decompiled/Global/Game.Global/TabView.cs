using System;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global;

[Serializable]
[Obsolete("Переходим на ChosenClickUpdater и ChosenTabView")]
public class TabView<T>
{
	[SerializeField]
	private GameObject _notification;

	private bool? _isActive;

	private TransitionType? _state;

	[field: SerializeField]
	public T Tab { get; private set; }

	[field: SerializeField]
	public CompositeButtonView Button { get; private set; }

	[field: SerializeField]
	public StateGroup State { get; private set; }

	[field: SerializeField]
	public bool ScrollEnabled { get; private set; }

	public void SetActive(bool value)
	{
	}

	public void SetSelected(bool isSelected)
	{
	}

	public void SetNotification(bool active)
	{
	}
}
