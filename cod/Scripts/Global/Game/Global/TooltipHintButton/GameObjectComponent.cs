using System;
using UnityEngine;

namespace Game.Global.TooltipHintButton
{
	[Serializable]
	public class GameObjectComponent<T> where T : Component
	{
		public GameObject GameObject { get; private set; }

		public T Component { get; private set; }
	}
}
