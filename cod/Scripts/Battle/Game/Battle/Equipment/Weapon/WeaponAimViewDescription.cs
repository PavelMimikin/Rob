using System;
using Core;
using Models.References;
using UnityEngine;

namespace Game.Battle.Equipment.Weapon
{
	[Serializable]
	public class WeaponAimViewDescription
	{
		[field: SerializeField]
		public IdentifiedProperty<AimModeDescription> Identified { get; private set; }

		[field: SerializeField]
		public bool UsesOptics { get; private set; }

		[field: SerializeField]
		public float FocalLengthAim { get; private set; }

		[field: SerializeField]
		public float AimingFOV { get; private set; }
	}
}
