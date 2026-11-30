using Core;
using Game.Global.UI.SkinCenter;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	public class CharacterTabViewDescriptions : ViewDescriptions<CharacterTabDescription, CharacterTabViewDescription>
	{
		[field: SerializeField]
		public float AnimationCooldown { get; private set; }
	}
}
