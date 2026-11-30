using UI;
using UnityEngine;

namespace Game.Battle.EntityModel.AccessEntity
{
	[ExecuteAlways]
	public class AnimatedProgressTextView : MonoBehaviour
	{
		[SerializeField]
		private TextLabel<int> _text;

		private int _wasProgress;

		[field: SerializeField]
		public int Progress { get; private set; }

		private void OnEnable()
		{
		}

		public void Update()
		{
		}
	}
}
