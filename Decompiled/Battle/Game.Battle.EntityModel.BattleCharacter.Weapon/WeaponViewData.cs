using System;
using System.Runtime.CompilerServices;
using Core;
using Models.References;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Weapon;

[Serializable]
public class WeaponViewData
{
	[field: SerializeField]
	public IdentifiedProperty<AimModeDescription> Identified { get; private set; }

	[field: SerializeField]
	public Vector3 Scale
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public Vector3 Rotation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}
}
