using System;
using System.Collections.Generic;
using Core;
using Framework.Core.Identified;
using Models.References.Weapon;
using Models.Utils.Collections;
using UnityEngine;

namespace Game.Battle.Equipment.Weapon
{
	[Serializable]
	public class BattleWeaponSkinViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[SerializeField]
		private BattleWeaponSkinModificationDescription[] _weapons;

		private Dictionary<WeaponDescription, BattleWeaponSkinModificationDescription> _weaponsDict;

		[field: SerializeField]
		public IdentifiedProperty<WeaponSkinDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public ReadOnlyDictionaryNonAlloc<WeaponDescription, BattleWeaponSkinModificationDescription> Weapons { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
