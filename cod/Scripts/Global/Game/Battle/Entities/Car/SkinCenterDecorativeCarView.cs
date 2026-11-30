using Content.ContentWrappers;
using UnityEngine;

namespace Game.Battle.Entities.Car
{
	[SelectionBase]
	public class SkinCenterDecorativeCarView : MonoBehaviour, IComponentContent
	{
		[field: SerializeField]
		public CarMaterialView CarMaterialView { get; private set; }

		[field: SerializeField]
		public CarHeadlightsView CarHeadlightsView { get; private set; }

		[field: SerializeField]
		public Transform[] RotatedDetails { get; private set; }

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
