using Framework.Replication.Data.Primitive;
using Models.References.Character;

namespace Models.Models.Armed
{
	public class ArmedModel
	{
		private readonly BattleCharacterSkeletonDeformationConfig _battleCharacterSkeletonDeformationDescription;

		private readonly IPrimitiveData<bool> _isArmed;

		public bool IsArmed
		{
			get
			{
				return false;
			}
		}

		public long EndTs { get; private set; }

		public ArmedModel(BattleCharacterSkeletonDeformationConfig battleCharacterSkeletonDeformationDescription, IPrimitiveData<bool> isArmed)
		{
		}

		public void Start(long now)
		{
		}

		public void Stop()
		{
		}
	}
}
