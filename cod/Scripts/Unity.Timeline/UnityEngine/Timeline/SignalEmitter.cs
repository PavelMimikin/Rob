using System;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	[Serializable]
	[CustomStyle("SignalEmitter")]
	[ExcludeFromPreset]
	public class SignalEmitter : Marker, INotification, INotificationOptionProvider
	{
		[SerializeField]
		private bool m_Retroactive;

		[SerializeField]
		private bool m_EmitOnce;

		[SerializeField]
		private SignalAsset m_Asset;

		public bool retroactive
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool emitOnce
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public SignalAsset asset
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		PropertyName INotification.id
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(PropertyName);
			}
		}

		NotificationFlags INotificationOptionProvider.flags
		{
			get
			{
				return (NotificationFlags)0;
			}
		}
	}
}
