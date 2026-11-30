using UnityEngine;

namespace Game.Battle.EntityModel.Roulette
{
	public class ChipView : MonoBehaviour
	{
		[SerializeField]
		private MeshRenderer _chipsRenderer;

		public float Height { get; private set; }

		private void Awake()
		{
		}
	}
}
