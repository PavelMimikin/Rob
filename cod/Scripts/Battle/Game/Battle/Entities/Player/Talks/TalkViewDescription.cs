using System;
using System.Collections.Generic;
using Core;
using Framework.Core.Identified;
using Models.References.Battle;
using TalkSystem;

namespace Game.Battle.Entities.Player.Talks
{
	[Serializable]
	public class TalkViewDescription : IIdentified
	{
		public IdentifiedProperty<TalkDescription> Identified;

		public List<IdentifiedProperty<PlayerRoleDescription>> Roles;

		public TalkGraph Graph;

		public string Id
		{
			get
			{
				return null;
			}
		}

		public bool HasRole(string roleId)
		{
			return false;
		}

		public static implicit operator TalkGraph(TalkViewDescription viewDescription)
		{
			return null;
		}
	}
}
