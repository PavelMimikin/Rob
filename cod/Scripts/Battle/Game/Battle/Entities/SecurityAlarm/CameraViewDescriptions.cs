using AK.Wwise;
using Content.ContentWrappers;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.Entities.SecurityAlarm
{
	[CreateAssetMenu(fileName = "CameraViewDescriptions", menuName = "ScriptableObjects/ViewDescription/CameraViewDescriptions")]
	public class CameraViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReference _explosion;

		[field: SerializeField]
		public Vector3 MarkerPosOffset { get; private set; }

		[field: SerializeField]
		public Event Broken { get; private set; }

		[field: SerializeField]
		public Event Hacked { get; private set; }

		[field: SerializeField]
		public Event Detected { get; private set; }

		public PooledLoadedComponentContent<ParticleSystem> Explosion { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
