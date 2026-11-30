using Core;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.EntityModel.CopJob
{
	public class CopJobView : MonoBehaviour
	{
		[SerializeField]
		private IdentifiedProperty<TalkDescription> _talkDescription;

		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public Vector3 MapMarkerPosition { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public TalkDialogSceneView TalkDialogSceneView { get; private set; }

		public TalkDescription Talk
		{
			get
			{
				return null;
			}
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
