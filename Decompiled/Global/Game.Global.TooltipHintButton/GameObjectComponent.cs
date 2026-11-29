using System;
using UnityEngine;

namespace Game.Global.TooltipHintButton;

[Serializable]
public class GameObjectComponent<T> where T : Component
{
	[field: SerializeField]
	public GameObject GameObject { get; private set; }

	[field: SerializeField]
	public T Component { get; private set; }
}
