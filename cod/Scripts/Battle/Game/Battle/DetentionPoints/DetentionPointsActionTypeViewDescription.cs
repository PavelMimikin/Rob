using System;
using Core;
using Framework.Core.Identified;
using Models.References.DetentionPoints;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.DetentionPoints
{
	[Serializable]
	public class DetentionPointsActionTypeViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<DetentionPointsActionTypeDescription> Identified { get; private set; }

		[field: SerializeField]
		public LocalizedString PersonalNotificationLabel { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
