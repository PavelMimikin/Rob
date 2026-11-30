using AK.Wwise;
using UnityEngine;

namespace Game.Battle.Entities.Plot.CashLoot
{
	[RequireComponent(typeof(Collider))]
	public class CashZoneSoundView : MonoBehaviour
	{
		[SerializeField]
		private Event _exitEvent;

		private int _spatialStructId;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void OnTriggerExitCallback(int _, Collider other)
		{
		}
	}
}
