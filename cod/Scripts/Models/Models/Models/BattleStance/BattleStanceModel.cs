using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Character;

namespace Models.Models.BattleStance
{
	public class BattleStanceModel
	{
		private readonly BattleCharacterSkeletonDeformationConfig _battleCharacterSkeletonDeformationDescription;

		private readonly IPrimitiveData<BattleStanceDescription> _battleStance;

		public BattleStanceDescription BattleStance
		{
			get
			{
				return null;
			}
		}

		public long EndTs { get; private set; }

		public BattleStanceModel(BattleCharacterSkeletonDeformationConfig battleCharacterSkeletonDeformationDescription, IPrimitiveData<BattleStanceDescription> battleStance)
		{
		}

		public void StartWeaponStance(long now)
		{
		}

		public void StartBoxingStance(long now)
		{
		}

		private void StartBattleStance(long now, BattleStanceDescription battleStanceDescription)
		{
		}

		public void Stop()
		{
		}
	}
}
