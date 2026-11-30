using UnityEngine;

namespace Game.Battle.Inputs
{
	public class ShotParamsModel
	{
		public bool IsSet { get; private set; }

		public long PlayerTs { get; private set; }

		public Vector3 LookDirection { get; private set; }

		public bool IsFirstInQueue { get; private set; }

		public bool IsFollowingPrevious { get; private set; }

		public void Set(long playerTs, Vector3 lookDirection, bool isFirstInQueue, bool isFollowingPreviousShot)
		{
		}

		public void Unset()
		{
		}
	}
}
