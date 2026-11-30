using Game.Battle.EntityModel.Helicopter.Models;
using UnityEngine;

namespace Game.Battle.EntityModel.Helicopter.Stats.View
{
	public class HelicopterStatsDebugView : MonoBehaviour
	{
		[SerializeField]
		private GameObject _gameObject;

		[DebugGUIPrint]
		public float ForwardVelocityInMS;

		[DebugGUIPrint]
		public float ForwardVelocityInKH;

		[DebugGUIPrint]
		public float SideVelocityInMS;

		[DebugGUIPrint]
		public float SideVelocityInKH;

		[DebugGUIPrint]
		public float Height;

		private HelicopterEntityModel _helicopterEntityModel;

		private bool _isEnabled;

		private void Start()
		{
		}

		public void SetEnabled(bool value)
		{
		}

		public void SetHelicopter(HelicopterEntityModel helicopterEntityModel)
		{
		}
	}
}
