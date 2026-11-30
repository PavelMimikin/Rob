using Core;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle
{
	public class BaseEntityBarterView : MonoBehaviour
	{
		[SerializeField]
		private IdentifiedProperty<TalkDescription> _talkDescription;

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public TalkDialogSceneView TalkDialogSceneView { get; private set; }

		public TalkDescription Talk
		{
			get
			{
				return null;
			}
		}
	}
}
