using System;
using Game.Global.UI.SkinCenter;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	[Serializable]
	public class CharacterGroupTitles
	{
		[field: SerializeField]
		public SkinCenterCharacterType WeaponType { get; private set; }

		[field: SerializeField]
		public LocalizedString Title { get; private set; }
	}
}
