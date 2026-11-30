using UnityEngine;

namespace Game.Battle.TargetHint
{
	[CreateAssetMenu(fileName = "TargetHintViewDescriptions", menuName = "ScriptableObjects/ViewDescription/TargetHintViewDescriptions")]
	public class TargetHintViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		public TargetHintViewDescription KeyboardDescription;

		[SerializeField]
		public TargetHintViewDescription TouchDescription;

		[SerializeField]
		public float MinDistance;

		[SerializeField]
		public float MaxDistance;

		[SerializeField]
		public float MinVehicleDistance;

		[SerializeField]
		public float MaxVehicleDistance;

		public float MaxDistanceSqr { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
