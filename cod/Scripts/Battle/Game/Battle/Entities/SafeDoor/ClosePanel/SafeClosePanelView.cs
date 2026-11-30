using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.Entities.SafeDoor.ClosePanel
{
	public class SafeClosePanelView : MonoBehaviour
	{
		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; set; }
	}
}
