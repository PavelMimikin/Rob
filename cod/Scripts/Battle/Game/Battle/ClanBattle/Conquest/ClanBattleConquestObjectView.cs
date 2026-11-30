using Game.Battle.Target;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.ClanBattle.Conquest
{
	public class ClanBattleConquestObjectView : MonoBehaviour
	{
		public enum ConquestObjectState
		{
			Disabled = 0,
			Enabled = 1
		}

		[SerializeField]
		private Vector3 _markerRoot;

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ConquestObjectState> StateElement { get; private set; }

		public Vector3 MarkerRoot
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}
	}
}
