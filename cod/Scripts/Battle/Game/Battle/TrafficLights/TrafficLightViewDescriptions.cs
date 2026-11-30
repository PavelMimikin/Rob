using UnityEngine;

namespace Game.Battle.TrafficLights
{
	[CreateAssetMenu(fileName = "TrafficLightViewDescriptions", menuName = "ScriptableObjects/TrafficLightViewDescriptions")]
	public class TrafficLightViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
	{
		public static readonly int GlowValueName;

		public static readonly int UseBlinkName;

		[Tooltip("Время которое будут одновременно гореть оба красных, мс ")]
		[SerializeField]
		private int _intersectionRedDuration;

		[SerializeField]
		private TrafficLightSignalParameters _vehicle;

		[SerializeField]
		private TrafficLightSignalParameters _pedestrian;

		[Tooltip("Время зеленой фазы, мс ")]
		[field: SerializeField]
		public int GreenDuration { get; private set; }

		[Tooltip("Время желтой фазы, мс ")]
		[field: SerializeField]
		public int YellowDuration { get; private set; }

		public int TotalLoop { get; private set; }

		public int OncomingDelta { get; private set; }

		public TrafficLightSignalParameters GetTrafficLightSignalParameters(TrafficLightType trafficLightType)
		{
			return null;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
