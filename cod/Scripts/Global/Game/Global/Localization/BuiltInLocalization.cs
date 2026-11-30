using Game.Global.EpicOnlineServices;
using Game.Global.Hardware;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Localization
{
	[CreateAssetMenu(fileName = "BuiltInLocalization", menuName = "ScriptableObjects/Localizations/BuiltInLocalization")]
	public class BuiltInLocalization : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private LocalizedString _missing;

		[field: SerializeField]
		public LocalizedString ErrorOutdatedVersion { get; private set; }

		[field: SerializeField]
		public LocalizedString ErrorServerConnectionLost { get; private set; }

		[field: SerializeField]
		public LocalizedString ErrorLoggedInOnAnotherDevice { get; private set; }

		[field: SerializeField]
		public LocalizedString SomethingWentWrong { get; private set; }

		[field: SerializeField]
		public LocalizedString ErrorContentLoading { get; private set; }

		[field: SerializeField]
		public LocalizedString ErrorAccount { get; private set; }

		[field: SerializeField]
		public LocalizedString JoinRealmUsersCountReachedCapError { get; private set; }

		[field: SerializeField]
		public EosLocalization EosLocalization { get; private set; }

		[field: SerializeField]
		public AntiCheatLocalization AntiCheatLocalization { get; private set; }

		[field: SerializeField]
		public HardwareWarningLocalization HardwareWarningLocalization { get; private set; }

		public static LocalizedString Missing { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
