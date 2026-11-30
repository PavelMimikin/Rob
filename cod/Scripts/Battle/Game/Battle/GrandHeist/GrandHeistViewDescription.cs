using System;
using Core;
using Framework.Core.Identified;
using Models.References.GrandHeist;
using UI;
using UnityEngine;

namespace Game.Battle.GrandHeist
{
	[Serializable]
	public class GrandHeistViewDescription : IIdentified
	{
		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public IdentifiedProperty<GrandHeistDescription> Identified { get; private set; }

		[field: SerializeField]
		public Text GlobalNotification { get; private set; }

		[field: SerializeField]
		public Text ChatMessage { get; private set; }
	}
}
