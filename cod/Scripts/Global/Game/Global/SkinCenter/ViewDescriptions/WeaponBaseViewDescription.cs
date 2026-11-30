using System;
using Core;
using Framework.Core.Identified;
using Game.Global.SkinCenter.UI.Models;
using Models.References.Weapon;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	[Serializable]
	public class WeaponBaseViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<WeaponBaseDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public SkinCenterWeaponType WeaponType { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: Header("Skin Center")]
		[field: SerializeField]
		public float SkinCenterZoomInDistance { get; private set; }

		[field: SerializeField]
		public float SkinCenterZoomOutDistance { get; private set; }
	}
}
