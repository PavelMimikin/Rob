using UI;
using UnityEngine;

namespace Game.Battle.Ui
{
	public class CarControlView : MonoBehaviour
	{
		[field: SerializeField]
		public PointerButtonView SteeringLeft { get; private set; }

		[field: SerializeField]
		public PointerButtonView SteeringRight { get; private set; }

		[field: SerializeField]
		public PointerButtonView PedalForward { get; private set; }

		[field: SerializeField]
		public PointerButtonView PedalBack { get; private set; }

		[field: SerializeField]
		public PointerButtonView LeaveCarButton { get; private set; }

		[field: SerializeField]
		public PointerButtonView HandbrakeButton { get; private set; }

		public Vector2 ReadDirection()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public bool ReadBurnout()
		{
			return false;
		}
	}
}
