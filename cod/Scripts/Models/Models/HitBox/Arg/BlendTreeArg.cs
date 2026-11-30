using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.Models.BattleCharacter;
using Models.Models.WorldEntities;

namespace Models.HitBox.Arg
{
	public class BlendTreeArg : EnumItem
	{
		private static readonly Enum<BlendTreeArg> _enum;

		private readonly Func<long, BattleCharacterModel, WorldEntitiesModel, float> _calculateFunc;

		public static readonly BlendTreeArg Crouch;

		public static readonly BlendTreeArg MoveModeX;

		public static readonly BlendTreeArg MoveModeY;

		public static readonly BlendTreeArg RelativeVelocityDirectionX;

		public static readonly BlendTreeArg RelativeVelocityDirectionY;

		public static readonly BlendTreeArg Armed;

		public static readonly BlendTreeArg VehicleInputX;

		public static readonly BlendTreeArg VehicleInputY;

		public static readonly BlendTreeArg VehicleInputZ;

		public static readonly BlendTreeArg KnockoutDirectionX;

		public static readonly BlendTreeArg KnockoutDirectionY;

		public static readonly BlendTreeArg Sprint;

		public static readonly BlendTreeArg AimY;

		public static readonly BlendTreeArg Boxing;

		public static ReadOnlyEnum<BlendTreeArg> Enum
		{
			get
			{
				return null;
			}
		}

		private BlendTreeArg(string id, Func<long, BattleCharacterModel, WorldEntitiesModel, float> calculateFunc)
			: base(null, 0)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public float Calculate(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel)
		{
			return 0f;
		}
	}
}
