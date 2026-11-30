using Core;
using Game.Battle.Target;
using Models.References.PlotContainers;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Battle.Entities.Plot.PlotContainers.Views
{
	public class PlotContainerView : MonoBehaviour
	{
		private bool _isBreach;

		[field: SerializeField]
		public IdentifiedProperty<PlotContainerContextDescription> Identified { get; private set; }

		[field: SerializeField]
		public Transform MarkerRoot { get; set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; set; }

		[field: SerializeField]
		public Collider Collider { get; set; }

		[field: SerializeField]
		public TweenGroup Animation { get; set; }

		public void SetAnimationProgress(bool isOpened, float progress)
		{
		}

		public void SetOpened(bool isOpened)
		{
		}
	}
}
