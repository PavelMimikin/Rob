using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Entities.Player.Models;

public class PlayerCameraModel
{
	public Vector3 FollowPosition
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

	public float ShoulderSwitchProgress { get; set; }
}
