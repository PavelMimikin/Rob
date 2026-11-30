using System;

namespace Game.Global.TooltipHintButton
{
	[Serializable]
	public class KeyValue<TKey, TValue>
	{
		public TKey Key { get; private set; }

		public TValue Value { get; private set; }
	}
}
