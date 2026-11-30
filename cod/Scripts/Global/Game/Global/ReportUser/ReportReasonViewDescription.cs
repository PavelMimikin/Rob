using System;
using Core;
using Framework.Core.Identified;
using Models.References.Ban;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.ReportUser
{
	[Serializable]
	public class ReportReasonViewDescription : IIdentified
	{
		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public IdentifiedProperty<ReportReasonDescription> Identified { get; private set; }

		[field: SerializeField]
		public LocalizedString Label { get; private set; }
	}
}
