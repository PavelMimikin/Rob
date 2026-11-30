using AK.Wwise;
using UnityEngine;

namespace Game.Global.Prison
{
	[CreateAssetMenu(fileName = "PrisonSoundViewDescription", menuName = "ScriptableObjects/PrisonSoundViewDescription")]
	public class PrisonSoundViewDescription : ScriptableObject
	{
		[field: Header("Accusation dialog")]
		[field: SerializeField]
		public Event RunOrAwayEvent { get; private set; }

		[field: SerializeField]
		public Event AccusationEvent { get; private set; }

		[field: SerializeField]
		public Event DeviationEvent { get; private set; }

		[field: SerializeField]
		public Event BlackScreenAndImprisonmentEvent { get; private set; }

		[field: SerializeField]
		public Event BlackScreenToPrisonEvent { get; private set; }
	}
}
