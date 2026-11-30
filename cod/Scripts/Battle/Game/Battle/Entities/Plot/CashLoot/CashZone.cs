using UnityEngine;

namespace Game.Battle.Entities.Plot.CashLoot
{
	[RequireComponent(typeof(Collider))]
	public class CashZone : MonoBehaviour
	{
		[SerializeField]
		private float _cooldownInSeconds;

		private int _spatialStructId;

		private float _emitCooldownEndTs;

		[field: SerializeField]
		public GameObject SoundEmitter { get; private set; }

		public bool HasCash { get; set; }

		public bool InCooldown
		{
			get
			{
				return false;
			}
		}

		public void SetCooldown()
		{
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
