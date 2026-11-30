using AK.Wwise;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Location.Rustling
{
	[RequireComponent(typeof(Collider))]
	public class BushesSoundView : MonoBehaviour
	{
		[SerializeField]
		private GameObject _soundEmitter;

		[SerializeField]
		private Event _startEvent;

		[SerializeField]
		private Event _endEvent;

		private int _spatialStructId;

		private int _rustleObjectEntranceCount;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		private void OnTriggerEnterCallback(int _, Collider other)
		{
		}

		private void OnTriggerExitCallback(int _, Collider other)
		{
		}
	}
}
