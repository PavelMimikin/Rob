using System;
using AK.Wwise;
using Core;
using Framework.Core.Identified;
using Models.References.Battle;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Role
{
	[Serializable]
	public class CharacterRoleViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<PlayerRoleDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public LocalizedString Tip { get; private set; }

		[field: SerializeField]
		public Switch RoleSwitch { get; private set; }
	}
}
