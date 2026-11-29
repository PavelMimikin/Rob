using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Inputs;

public class ShotParamsModel
{
	public bool IsSet { get; private set; }

	public long PlayerTs { get; private set; }

	public Vector3 LookDirection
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

	public bool IsFirstInQueue { get; private set; }

	public bool IsFollowingPrevious { get; private set; }

	public void Set(long playerTs, Vector3 lookDirection, bool isFirstInQueue, bool isFollowingPreviousShot)
	{
	}

	public void Unset()
	{
	}
}
