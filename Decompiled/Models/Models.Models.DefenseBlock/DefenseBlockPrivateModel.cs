using Models.Data.DefenseBlock;
using Models.Models.PlotBuildingDefenseBlockModuleSlotsModel;
using Models.Models.PrimitiveModel;
using Models.References.DefenseBlock;

namespace Models.Models.DefenseBlock;

public class DefenseBlockPrivateModel
{
	public int Id { get; }

	public int BaseDefensePoints { get; }

	public IPlotBuildingDefenseBlockModuleSlotsModel<DefenseBlockDefenseModuleDescription> DefenseModuleSlotsModel { get; }

	public IPlotBuildingDefenseBlockModuleSlotsModel<DefenseBlockSpecialModuleDescription> SpecialModuleSlotsModel { get; }

	public IPrimitiveModel<int> DefensePointsModel { get; }

	public long AlarmModuleCooldownEndTs { get; set; }

	public DefenseBlockPrivateModel(int id, DefenseBlockPrivateData data)
	{
	}

	public int CalculateModifierPoints()
	{
		return 0;
	}

	public bool ContainsSpecialModuleByType(DefenseBlockSpecialModuleTypeDescription type)
	{
		return false;
	}

	public void Repair()
	{
	}

	public void Clear()
	{
	}
}
