using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Models.PrimitiveModel;
using Models.References.Cop;

namespace Models.Models.PoliceBadgeRepository
{
	public class PoliceBadgeRepositoryAmountsModel
	{
		private readonly Dictionary<PoliceBadgeDescription, IPrimitiveModel<int>> _models;

		public IPrimitiveModel<int> this[PoliceBadgeDescription description]
		{
			get
			{
				return null;
			}
		}

		public PoliceBadgeRepositoryAmountsModel(IReferenceMapData<PoliceBadgeDescription, IPrimitiveData<int>> policeBadgesData)
		{
		}

		public void Reset()
		{
		}
	}
}
