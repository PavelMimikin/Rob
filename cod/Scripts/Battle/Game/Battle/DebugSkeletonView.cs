using UnityEngine;

namespace Game.Battle
{
	public class DebugSkeletonView : MonoBehaviour
	{
		[SerializeField]
		private Transform _root;

		[SerializeField]
		private Transform[] _transforms;

		[SerializeField]
		private Color _link;

		[SerializeField]
		private Color _node;

		private void OnDrawGizmos()
		{
		}

		private void DrawChild(Transform parent)
		{
		}
	}
}
