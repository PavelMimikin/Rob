using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.SimpleDotPhysics.Models;

public class SleepStateSimpleDotPhysicsModel
{
	public Vector3 LastPosition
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

	public bool IsSleeping { get; set; }

	public bool IsSleepingStateChanged { get; set; }
}
