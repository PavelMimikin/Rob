using UnityEngine;

namespace Game.Battle.Entities.Player.Debug;

public class DebugEntityIdView : MonoBehaviour
{
	[SerializeField]
	private bool _enabled;

	[SerializeField]
	[Min(0f)]
	private float _distance;

	[SerializeField]
	[Range(1f, 90f)]
	private float _coneHalfAngle;

	public bool IsEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float Distance => 0f;

	public float ConeHalfAngle => 0f;

	public float SqrDistance => 0f;
}
