using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.Entities.Building
{
	public class CumulativeChargerView : MonoBehaviour
	{
		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; set; }
	}
}
