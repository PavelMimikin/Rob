using Game.Battle.Target;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Battle.Entities.RefillAmmo
{
	public class RefillAmmoView : MonoBehaviour
	{
		private bool _isOpened;

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; set; }

		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public TweenGroup OpenAnim { get; set; }

		public void SetOpened(bool isOpened, bool immediately)
		{
		}
	}
}
