using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	public class PrefabControlPlayable : PlayableBehaviour
	{
		private GameObject m_Instance;

		public GameObject prefabInstance
		{
			get
			{
				return null;
			}
		}

		public static ScriptPlayable<PrefabControlPlayable> Create(PlayableGraph graph, GameObject prefabGameObject, Transform parentTransform)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ScriptPlayable<PrefabControlPlayable>);
		}

		public GameObject Initialize(GameObject prefabGameObject, Transform parentTransform)
		{
			return null;
		}

		public override void OnPlayableDestroy(Playable playable)
		{
		}

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
		}

		public override void OnBehaviourPause(Playable playable, FrameData info)
		{
		}

		private static void SetHideFlagsRecursive(GameObject gameObject)
		{
		}
	}
}
