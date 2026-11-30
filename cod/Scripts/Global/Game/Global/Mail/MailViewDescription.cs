using System;
using Core;
using Framework.Core.Identified;
using Models.References.Mail;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Mail
{
	[Serializable]
	public class MailViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<MailDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public LocalizedString Title { get; private set; }

		[field: SerializeField]
		public LocalizedString Body { get; private set; }
	}
}
