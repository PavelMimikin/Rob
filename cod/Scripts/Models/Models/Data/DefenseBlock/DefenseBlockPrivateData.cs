using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.DefenseBlock;

namespace Models.Data.DefenseBlock
{
	public class DefenseBlockPrivateData : CompositeData
	{
		[CompilerGenerated]
		private readonly DefenseBlockDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DefenseBlockDefenseModuleSlotsData _003CDefenseModuleSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DefenseBlockSpecialModuleSlotsData _003CSpecialModuleSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CDefensePoints_003Ek__BackingField;

		public DefenseBlockDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public DefenseBlockDefenseModuleSlotsData DefenseModuleSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseModuleSlots_003Ek__BackingField;
			}
		}

		public DefenseBlockSpecialModuleSlotsData SpecialModuleSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CSpecialModuleSlots_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> DefensePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CDefensePoints_003Ek__BackingField;
			}
		}

		public DefenseBlockPrivateData(DefenseBlockDescription description)
		{
		}

		public DefenseBlockPrivateData(DefenseBlockDescription description, DefenseBlockDefenseModuleSlotsData defenseModuleSlots, DefenseBlockSpecialModuleSlotsData specialModuleSlots, IPrimitiveData<int> defensePoints)
		{
		}
	}
}
