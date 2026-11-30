using UnityEngine;

namespace Game.Battle.Entities.Player.Debug
{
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

		public float Distance
		{
			get
			{
				return 0f;
			}
		}

		public float ConeHalfAngle
		{
			get
			{
				return 0f;
			}
		}

		public float SqrDistance
		{
			get
			{
				return 0f;
			}
		}
	}
}
