using AK.Wwise;
using Game.Battle.Target;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Battle.Entities.WindowBlinds
{
	public class WindowBlindsView : MonoBehaviour
	{
		[field: SerializeField]
		public TweenGroup OpenCloseAnimation { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; set; }

		[field: SerializeField]
		public Event Open { get; private set; }

		[field: SerializeField]
		public Event Close { get; private set; }

		[field: SerializeField]
		public GameObject SoundEmitter { get; private set; }
	}
}
