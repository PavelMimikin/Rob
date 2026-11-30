using UnityEngine;

namespace Game.Global.Prison
{
	[CreateAssetMenu(fileName = "PrisonViewDescription", menuName = "ScriptableObjects/PrisonViewDescription")]
	public class PrisonViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public PrisonLocalization PrisonLocalization { get; private set; }

		[field: SerializeField]
		public PrisonSoundViewDescription PrisonSoundViewDescription { get; private set; }

		[field: SerializeField]
		public NicknameValidationDescription NicknameValidationDescription { get; private set; }
	}
}
