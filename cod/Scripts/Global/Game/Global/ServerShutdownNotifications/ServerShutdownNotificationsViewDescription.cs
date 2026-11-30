using System;
using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.ServerShutdownNotifications
{
	[CreateAssetMenu(fileName = "ServerShutdownNotifications", menuName = "ScriptableObjects/ViewDescription/ServerShutdownNotificationsDescription", order = 0)]
	public class ServerShutdownNotificationsViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[Serializable]
		public struct DeltaTime
		{
			[TimestampToDateTime]
			public long Time;
		}

		[SerializeField]
		private List<DeltaTime> _deltaTimes;

		[TimestampToDateTime]
		public long NotificationDuration;

		[field: SerializeField]
		public LocalizedString HoursLocalizedString { get; private set; }

		[field: SerializeField]
		public LocalizedString MinutesLocalizedString { get; private set; }

		[field: SerializeField]
		public LocalizedString SecondsLocalizedString { get; private set; }

		public IReadOnlyList<long> DeltaTimesForNotification { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
