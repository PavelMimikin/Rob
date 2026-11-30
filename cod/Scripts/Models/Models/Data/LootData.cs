using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Battle;
using Models.References.Character.Customizer;

namespace Models.Data
{
	public class LootData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSpawnTickIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<CharacterBagDescription> _003CBagDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<PlayerRoleDescription> _003CRole_003Ek__BackingField;

		public IPrimitiveData<int> SpawnTickIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnTickIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> X
		{
			[CompilerGenerated]
			get
			{
				return _003CX_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> Y
		{
			[CompilerGenerated]
			get
			{
				return _003CY_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> Z
		{
			[CompilerGenerated]
			get
			{
				return _003CZ_003Ek__BackingField;
			}
		}

		public IPrimitiveData<CharacterBagDescription> BagDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CBagDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<PlayerRoleDescription> Role
		{
			[CompilerGenerated]
			get
			{
				return _003CRole_003Ek__BackingField;
			}
		}
	}
}
