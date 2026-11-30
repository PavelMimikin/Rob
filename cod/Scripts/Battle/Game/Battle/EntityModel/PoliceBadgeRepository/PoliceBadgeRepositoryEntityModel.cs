using System.Runtime.CompilerServices;
using Models.Models.PoliceBadgeRepository;

namespace Game.Battle.EntityModel.PoliceBadgeRepository
{
	public class PoliceBadgeRepositoryEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly PoliceBadgeRepositoryModel _003CPoliceBadgeRepositoryModel_003Ek__BackingField;

		public PoliceBadgeRepositoryModel PoliceBadgeRepositoryModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceBadgeRepositoryModel_003Ek__BackingField;
			}
		}

		public PoliceBadgeRepositoryEntityModel(int entityId, PoliceBadgeRepositoryModel model)
			: base(0)
		{
		}
	}
}
