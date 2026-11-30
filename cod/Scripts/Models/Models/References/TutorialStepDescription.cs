using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References
{
	public class TutorialStepDescription : EnumItem
	{
		private static readonly Enum<TutorialStepDescription> _enum;

		[CompilerGenerated]
		private readonly bool _003CIsPrisonStep_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsHubStep_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsCityStep_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TutorialStepDescription _003CPrisonFirstTattooTalk_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TutorialStepDescription _003CPrisonFirstTattoo_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TutorialStepDescription _003CPrisonEscapeTalk_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TutorialStepDescription _003CPrisonEscape_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TutorialStepDescription _003CHubStartTalk_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TutorialStepDescription _003CHubRentCar_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TutorialStepDescription _003CHubGetInACar_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TutorialStepDescription _003CHubLeave_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TutorialStepDescription _003CCityEnter_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TutorialStepDescription _003CCityBecomeRobber_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TutorialStepDescription _003CCityFirstRobbery_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TutorialStepDescription _003CCityLeave_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TutorialStepDescription _003CHubFinishTalk_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TutorialStepDescription _003CFinished_003Ek__BackingField;

		public static ReadOnlyEnum<TutorialStepDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public bool IsPrisonStep
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPrisonStep_003Ek__BackingField;
			}
		}

		public bool IsHubStep
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHubStep_003Ek__BackingField;
			}
		}

		public bool IsCityStep
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCityStep_003Ek__BackingField;
			}
		}

		public static TutorialStepDescription PrisonFirstTattooTalk
		{
			[CompilerGenerated]
			get
			{
				return _003CPrisonFirstTattooTalk_003Ek__BackingField;
			}
		}

		public static TutorialStepDescription PrisonFirstTattoo
		{
			[CompilerGenerated]
			get
			{
				return _003CPrisonFirstTattoo_003Ek__BackingField;
			}
		}

		public static TutorialStepDescription PrisonEscapeTalk
		{
			[CompilerGenerated]
			get
			{
				return _003CPrisonEscapeTalk_003Ek__BackingField;
			}
		}

		public static TutorialStepDescription PrisonEscape
		{
			[CompilerGenerated]
			get
			{
				return _003CPrisonEscape_003Ek__BackingField;
			}
		}

		public static TutorialStepDescription HubStartTalk
		{
			[CompilerGenerated]
			get
			{
				return _003CHubStartTalk_003Ek__BackingField;
			}
		}

		public static TutorialStepDescription HubRentCar
		{
			[CompilerGenerated]
			get
			{
				return _003CHubRentCar_003Ek__BackingField;
			}
		}

		public static TutorialStepDescription HubGetInACar
		{
			[CompilerGenerated]
			get
			{
				return _003CHubGetInACar_003Ek__BackingField;
			}
		}

		public static TutorialStepDescription HubLeave
		{
			[CompilerGenerated]
			get
			{
				return _003CHubLeave_003Ek__BackingField;
			}
		}

		public static TutorialStepDescription CityEnter
		{
			[CompilerGenerated]
			get
			{
				return _003CCityEnter_003Ek__BackingField;
			}
		}

		public static TutorialStepDescription CityBecomeRobber
		{
			[CompilerGenerated]
			get
			{
				return _003CCityBecomeRobber_003Ek__BackingField;
			}
		}

		public static TutorialStepDescription CityFirstRobbery
		{
			[CompilerGenerated]
			get
			{
				return _003CCityFirstRobbery_003Ek__BackingField;
			}
		}

		public static TutorialStepDescription CityLeave
		{
			[CompilerGenerated]
			get
			{
				return _003CCityLeave_003Ek__BackingField;
			}
		}

		public static TutorialStepDescription HubFinishTalk
		{
			[CompilerGenerated]
			get
			{
				return _003CHubFinishTalk_003Ek__BackingField;
			}
		}

		public static TutorialStepDescription Finished
		{
			[CompilerGenerated]
			get
			{
				return _003CFinished_003Ek__BackingField;
			}
		}

		public static TutorialStepDescription Default
		{
			get
			{
				return null;
			}
		}

		private TutorialStepDescription(string id, bool isPrisonStep = false, bool isHubStep = false, bool isCityStep = false)
			: base(null, 0)
		{
		}
	}
}
