using Game.Battle.Target;
using UnityEngine;
using Utils.UiState;

namespace Game.Locations
{
	public class LootNodeView : MonoBehaviour
	{
		[SerializeField]
		private LightedView _lightedView;

		[field: SerializeField]
		public StateElementBase FullnessState { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; set; }

		[field: SerializeField]
		public ContainerAnimationView AnimationView { get; private set; }

		public void SetState(LootNodeState state)
		{
		}

		public bool TryGetLightedView(out LightedView view)
		{
			view = null;
			return false;
		}
	}
}
