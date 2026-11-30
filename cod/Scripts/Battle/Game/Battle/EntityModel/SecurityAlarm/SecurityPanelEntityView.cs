using Game.Battle.Target;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.EntityModel.SecurityAlarm
{
	public class SecurityPanelEntityView : MonoBehaviour
	{
		private bool _isHack;

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; set; }

		[field: SerializeField]
		public StateGroup Status { get; private set; }
	}
}
