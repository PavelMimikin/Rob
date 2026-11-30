using UnityEngine;

namespace Game.Battle
{
	public class LoadingScreenTipDescriptions : ScriptableObject
	{
		[field: SerializeField]
		public float TipUpdateTime { get; private set; }

		[field: SerializeField]
		public TipDescription[] Tips { get; private set; }
	}
}
