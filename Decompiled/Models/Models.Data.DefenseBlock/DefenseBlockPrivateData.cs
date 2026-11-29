using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.DefenseBlock;

namespace Models.Data.DefenseBlock;

public class DefenseBlockPrivateData : CompositeData
{
	public DefenseBlockDescription Description { get; }

	public DefenseBlockDefenseModuleSlotsData DefenseModuleSlots { get; }

	public DefenseBlockSpecialModuleSlotsData SpecialModuleSlots { get; }

	public IPrimitiveData<int> DefensePoints { get; }

	public DefenseBlockPrivateData(DefenseBlockDescription description)
	{
	}

	public DefenseBlockPrivateData(DefenseBlockDescription description, DefenseBlockDefenseModuleSlotsData defenseModuleSlots, DefenseBlockSpecialModuleSlotsData specialModuleSlots, IPrimitiveData<int> defensePoints)
	{
	}
}
