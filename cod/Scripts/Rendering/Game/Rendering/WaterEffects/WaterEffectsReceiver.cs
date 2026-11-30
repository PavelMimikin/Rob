using System.Collections.Generic;
using UnityEngine;

namespace Game.Rendering.WaterEffects
{
	public class WaterEffectsReceiver : MonoBehaviour
	{
		[SerializeField]
		private float _topPositionOS;

		[field: SerializeField]
		public List<Renderer> Renderers { get; private set; }

		[field: SerializeField]
		public bool IsOcean { get; private set; }

		[field: SerializeField]
		[field: Min(0f)]
		public float SizeX { get; private set; }

		[field: SerializeField]
		[field: Min(0f)]
		public float SizeZ { get; private set; }

		public float TopPositionWS
		{
			get
			{
				return 0f;
			}
		}

		private Vector3 CenterWS
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public float SqrDistance(Vector3 positionWS)
		{
			return 0f;
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private bool CanRegister()
		{
			return false;
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
