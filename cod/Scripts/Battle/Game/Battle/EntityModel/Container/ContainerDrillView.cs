using Content.ContentWrappers;
using UnityEngine;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle.EntityModel.Container
{
	public class ContainerDrillView : MonoBehaviour, IComponentContent
	{
		public enum ContainerDrillState
		{
			Drilling = 0,
			Finished = 1
		}

		[SerializeField]
		private EnumStateElement<ContainerDrillState> _drillingState;

		[SerializeField]
		private TweenGroup _drillingAnimation;

		public void SetDrillingState(ContainerDrillState state)
		{
		}

		public void ResetOnDisposeContent()
		{
		}
	}
}
