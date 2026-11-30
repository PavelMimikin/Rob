using Content.ContentWrappers;
using Game.Battle.Markers.Views;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.View
{
	public abstract class Marker3DView : MonoBehaviour, IComponentContent
	{
		[field: SerializeField]
		public MarkerTransformView TransformView { get; private set; }

		[field: SerializeField]
		public MarkerAlphaView AlphaView { get; private set; }

		public void ResetOnDisposeContent()
		{
		}

		protected abstract void ResetContent();
	}
}
