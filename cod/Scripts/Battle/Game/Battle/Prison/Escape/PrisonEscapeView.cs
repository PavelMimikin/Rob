using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.Prison.Escape
{
	public class PrisonEscapeView : MonoBehaviour
	{
		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Transform MarkerParent { get; private set; }
	}
}
