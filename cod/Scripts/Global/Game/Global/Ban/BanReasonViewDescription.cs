using System;
using Core;
using Framework.Core.Identified;
using Models.References.Ban;
using UI;
using UnityEngine;

namespace Game.Global.Ban
{
	[Serializable]
	public class BanReasonViewDescription : IIdentified
	{
		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public IdentifiedProperty<BanReasonDescription> Identified { get; private set; }

		[field: SerializeField]
		public Text Label { get; private set; }
	}
}
