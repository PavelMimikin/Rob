using AK.Wwise;
using Content.ContentWrappers;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Location.Rustling
{
	[RequireComponent(typeof(Collider))]
	public class RustlingSoundView : MonoBehaviour, IComponentContent
	{
		[SerializeField]
		private AkGameObj _gameObj;

		[SerializeField]
		private Event _rustling;

		[SerializeField]
		private Event _rustlingStop;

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

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
