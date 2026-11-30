using System.Runtime.CompilerServices;
using Models.Data.DefenseBlock;
using Models.Models.PlotBuildingDefenseBlockModuleSlotsModel;
using Models.Models.PrimitiveModel;
using Models.References.DefenseBlock;

namespace Models.Models.DefenseBlock
{
	public class DefenseBlockPrivateModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBaseDefensePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPlotBuildingDefenseBlockModuleSlotsModel<DefenseBlockDefenseModuleDescription> _003CDefenseModuleSlotsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPlotBuildingDefenseBlockModuleSlotsModel<DefenseBlockSpecialModuleDescription> _003CSpecialModuleSlotsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CDefensePointsModel_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public int BaseDefensePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CBaseDefensePoints_003Ek__BackingField;
			}
		}

		public IPlotBuildingDefenseBlockModuleSlotsModel<DefenseBlockDefenseModuleDescription> DefenseModuleSlotsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseModuleSlotsModel_003Ek__BackingField;
			}
		}

		public IPlotBuildingDefenseBlockModuleSlotsModel<DefenseBlockSpecialModuleDescription> SpecialModuleSlotsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSpecialModuleSlotsModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> DefensePointsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDefensePointsModel_003Ek__BackingField;
			}
		}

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
}
