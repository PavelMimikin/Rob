using System.Collections.Generic;
using Models.References;
using Models.References.Realm;

namespace Game.Realm.Map.Ownership
{
	public class RealmMapOwnershipChangesModel
	{
		public readonly HashSet<SectorDescription> NewSectorOwners;

		public readonly Dictionary<SectorDescription, HashSet<SettlementDescription>> NewSettlements;

		public bool HasChanges
		{
			get
			{
				return false;
			}
		}
	}
}
