using Game.Battle.FaceAnimation;
using UnityEngine;

namespace Game.Battle.Entities.Player.Talks
{
	public class TalkDialogSceneView : MonoBehaviour
	{
		[field: SerializeField]
		public FaceAnimationView FaceAnimationView { get; private set; }

		[field: SerializeField]
		public TalkAnimationView TalkAnimationView { get; private set; }

		private void OnDrawGizmos()
		{
		}
	}
}
