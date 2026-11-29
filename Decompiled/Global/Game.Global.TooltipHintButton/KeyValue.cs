using System;
using UnityEngine;

namespace Game.Global.TooltipHintButton;

[Serializable]
public class KeyValue<TKey, TValue>
{
	[field: SerializeField]
	public TKey Key { get; private set; }

	[field: SerializeField]
	public TValue Value { get; private set; }
}
