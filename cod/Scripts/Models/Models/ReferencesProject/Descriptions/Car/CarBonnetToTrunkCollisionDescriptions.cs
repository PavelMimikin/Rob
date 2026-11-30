using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Car;

namespace Models.ReferencesProject.Descriptions.Car
{
	public static class CarBonnetToTrunkCollisionDescriptions
	{
		private static readonly Enum<CarBonnetToTrunkCollisionDescription> _enum;

		[CompilerGenerated]
		private static readonly CarBonnetToTrunkCollisionDescription _003CDefault_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarBonnetToTrunkCollisionDescription _003CPolice_003Ek__BackingField;

		public static ReadOnlyEnum<CarBonnetToTrunkCollisionDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CarBonnetToTrunkCollisionDescription Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		public static CarBonnetToTrunkCollisionDescription Police
		{
			[CompilerGenerated]
			get
			{
				return _003CPolice_003Ek__BackingField;
			}
		}

		private static CarBonnetToTrunkCollisionDescription New(string id, bool canTurnAnotherCarWheels, bool wheelsCanBeTurned)
		{
			return null;
		}
	}
}
