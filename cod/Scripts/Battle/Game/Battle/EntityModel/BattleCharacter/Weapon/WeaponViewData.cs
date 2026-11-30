using System;
using Core;
using Models.References;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Weapon
{
	[Serializable]
	public class WeaponViewData
	{
		[field: SerializeField]
		public IdentifiedProperty<AimModeDescription> Identified { get; private set; }

		[field: SerializeField]
		public Vector3 Scale { get; private set; }

		[field: SerializeField]
		public Vector3 Rotation { get; private set; }
	}
}
