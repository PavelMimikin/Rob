using Core;
using Models.References.Roulette;
using UnityEngine;

namespace Game.Battle.EntityModel.Roulette
{
	public class RouletteBetView : MonoBehaviour
	{
		private static readonly int _playAnimation;

		[field: SerializeField]
		public IdentifiedProperty<RouletteBetDescription> Description { get; private set; }

		[field: SerializeField]
		public Collider Collider { get; private set; }

		[field: SerializeField]
		public GameObject Hover { get; private set; }

		[field: SerializeField]
		private Animator WinAnimation { get; set; }

		public Vector3 Position
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public void PlayWinAnimation()
		{
		}
	}
}
