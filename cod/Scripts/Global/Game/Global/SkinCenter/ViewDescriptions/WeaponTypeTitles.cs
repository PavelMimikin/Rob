using System;
using Game.Global.SkinCenter.UI.Models;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	[Serializable]
	public class WeaponTypeTitles
	{
		[field: SerializeField]
		public SkinCenterWeaponType WeaponType { get; private set; }

		[field: SerializeField]
		public LocalizedString Title { get; private set; }
	}
}
