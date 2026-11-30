using UnityEngine;

namespace Game.Global
{
	public class LoadingScreenBackgroundsViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public Sprite DefaultBackground { get; private set; }

		[field: SerializeField]
		public Sprite PrisonBackground { get; private set; }
	}
}
