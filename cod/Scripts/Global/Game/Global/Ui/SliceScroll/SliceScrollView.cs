using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.UI.SliceScroll
{
	public class SliceScrollView : MonoBehaviour
	{
		[field: SerializeField]
		public ScrollRect ScrollRect { get; private set; }

		[field: SerializeField]
		public GridLayoutGroup Grid { get; private set; }

		public bool NeedUpdate { get; set; }

		protected void OnEnable()
		{
		}

		protected void OnDisable()
		{
		}

		private void OnValueChanged(Vector2 _)
		{
		}
	}
}
