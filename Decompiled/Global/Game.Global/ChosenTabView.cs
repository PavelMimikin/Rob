using System;
using Game.Global.UI;
using UnityEngine;

namespace Game.Global;

[Serializable]
public class ChosenTabView<T>
{
	private bool? _isActive;

	[field: SerializeField]
	public T Tab { get; private set; }

	[field: SerializeField]
	public ChosenCompositeButtonView Button { get; private set; }

	public void SetActive(bool value)
	{
	}
}
