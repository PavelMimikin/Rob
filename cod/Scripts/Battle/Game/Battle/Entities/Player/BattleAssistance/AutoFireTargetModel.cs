using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class AutoFireTargetModel
	{
		private readonly BattleAssistanceTargetView _view;

		private Rect _rect;

		public bool IsPotentialTarget { get; set; }

		public bool IsColliderReachable { get; set; }

		public Vector3 WorldRectHalfSize
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public ref Rect ScreenRectRef
		{
			get
			{
				throw null;
			}
		}

		public AutoFireTargetModel(BattleAssistanceTargetView view)
		{
		}

		public void Reset()
		{
		}
	}
}
