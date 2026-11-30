using Core;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.Prison.Tattoo.Master
{
	public class TattooMasterView : MonoBehaviour
	{
		[SerializeField]
		private IdentifiedProperty<TalkDescription> _talkDescription;

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Transform MarkerParent { get; private set; }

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
