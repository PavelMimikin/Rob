using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Stats.Models;

public class PartyLerpOverlayPosition
{
	public Vector3 Position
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

	public float Progress { get; set; }

	public bool NeedLerp { get; set; }
}
