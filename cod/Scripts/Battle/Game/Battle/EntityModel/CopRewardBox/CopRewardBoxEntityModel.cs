using System.Runtime.CompilerServices;
using Models.Models.CopRewardBox;

namespace Game.Battle.EntityModel.CopRewardBox
{
	public class CopRewardBoxEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly CopRewardBoxModel _003CCopRewardBoxModel_003Ek__BackingField;

		public CopRewardBoxModel CopRewardBoxModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCopRewardBoxModel_003Ek__BackingField;
			}
		}

		public CopRewardBoxEntityModel(int entityId, CopRewardBoxModel copRewardBoxModel)
			: base(0)
		{
		}
	}
}
