using System.Runtime.CompilerServices;
using Game.Battle.Target.Debug;

namespace Game.Battle.Target
{
	public class TargetSubsystemsResultModel
	{
		[CompilerGenerated]
		private readonly UnityRaycastResultModel _003CUnityRaycastResultModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnitySpherecastResultModel _003CUnitySpherecastResultModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractAreasResultModel _003CInteractAreasResultModel_003Ek__BackingField;

		public UnityRaycastResultModel UnityRaycastResultModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUnityRaycastResultModel_003Ek__BackingField;
			}
		}

		public UnitySpherecastResultModel UnitySpherecastResultModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUnitySpherecastResultModel_003Ek__BackingField;
			}
		}

		public InteractAreasResultModel InteractAreasResultModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractAreasResultModel_003Ek__BackingField;
			}
		}

		public DebugEnableType EnableDebugType { get; set; }
	}
}
