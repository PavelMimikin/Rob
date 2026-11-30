using UnityEngine;

namespace Game.Locations
{
	public interface ITargetHintPosition
	{
		float MaxLenSqr { get; }

		Vector3 GetPosition();
	}
}
