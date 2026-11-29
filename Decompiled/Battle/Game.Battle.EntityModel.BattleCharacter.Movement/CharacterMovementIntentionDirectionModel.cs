using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Movement;

public class CharacterMovementIntentionDirectionModel
{
	public bool HasDirection { get; set; }

	public Vector2 Direction
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}
}
