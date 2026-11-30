using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.Models.Roulette;
using Models.References.Roulette;

namespace Models.ReferencesProject.Descriptions.Roulette
{
	public static class RouletteBetDescriptions
	{
		private static readonly Enum<RouletteBetDescription> _enum;

		[CompilerGenerated]
		private static readonly Dictionary<int, RouletteBetDescription> _003CStraightEnum_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly Dictionary<ValueTuple<int, int>, RouletteBetDescription> _003CSplitEnum_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly Dictionary<int, RouletteBetDescription> _003CStreetEnum_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly Dictionary<ValueTuple<int, int, int>, RouletteBetDescription> _003CBasketEnum_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly Dictionary<ValueTuple<int, int, int, int>, RouletteBetDescription> _003CCornerEnum_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly Dictionary<int, RouletteBetDescription> _003CSixLineEnum_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly Dictionary<int, RouletteBetDescription> _003CDozenEnum_003Ek__BackingField;

		public static readonly RouletteBetDescription Straight0;

		public static readonly RouletteBetDescription Straight1;

		public static readonly RouletteBetDescription Straight2;

		public static readonly RouletteBetDescription Straight3;

		public static readonly RouletteBetDescription Straight4;

		public static readonly RouletteBetDescription Straight5;

		public static readonly RouletteBetDescription Straight6;

		public static readonly RouletteBetDescription Straight7;

		public static readonly RouletteBetDescription Straight8;

		public static readonly RouletteBetDescription Straight9;

		public static readonly RouletteBetDescription Straight10;

		public static readonly RouletteBetDescription Straight11;

		public static readonly RouletteBetDescription Straight12;

		public static readonly RouletteBetDescription Straight13;

		public static readonly RouletteBetDescription Straight14;

		public static readonly RouletteBetDescription Straight15;

		public static readonly RouletteBetDescription Straight16;

		public static readonly RouletteBetDescription Straight17;

		public static readonly RouletteBetDescription Straight18;

		public static readonly RouletteBetDescription Straight19;

		public static readonly RouletteBetDescription Straight20;

		public static readonly RouletteBetDescription Straight21;

		public static readonly RouletteBetDescription Straight22;

		public static readonly RouletteBetDescription Straight23;

		public static readonly RouletteBetDescription Straight24;

		public static readonly RouletteBetDescription Straight25;

		public static readonly RouletteBetDescription Straight26;

		public static readonly RouletteBetDescription Straight27;

		public static readonly RouletteBetDescription Straight28;

		public static readonly RouletteBetDescription Straight29;

		public static readonly RouletteBetDescription Straight30;

		public static readonly RouletteBetDescription Straight31;

		public static readonly RouletteBetDescription Straight32;

		public static readonly RouletteBetDescription Straight33;

		public static readonly RouletteBetDescription Straight34;

		public static readonly RouletteBetDescription Straight35;

		public static readonly RouletteBetDescription Straight36;

		public static readonly RouletteBetDescription Split_0_1;

		public static readonly RouletteBetDescription Split_0_2;

		public static readonly RouletteBetDescription Split_0_3;

		public static readonly RouletteBetDescription Split_1_4;

		public static readonly RouletteBetDescription Split_1_2;

		public static readonly RouletteBetDescription Split_2_5;

		public static readonly RouletteBetDescription Split_2_3;

		public static readonly RouletteBetDescription Split_3_6;

		public static readonly RouletteBetDescription Split_4_7;

		public static readonly RouletteBetDescription Split_4_5;

		public static readonly RouletteBetDescription Split_5_8;

		public static readonly RouletteBetDescription Split_5_6;

		public static readonly RouletteBetDescription Split_6_9;

		public static readonly RouletteBetDescription Split_7_10;

		public static readonly RouletteBetDescription Split_7_8;

		public static readonly RouletteBetDescription Split_8_11;

		public static readonly RouletteBetDescription Split_8_9;

		public static readonly RouletteBetDescription Split_9_12;

		public static readonly RouletteBetDescription Split_10_13;

		public static readonly RouletteBetDescription Split_10_11;

		public static readonly RouletteBetDescription Split_11_14;

		public static readonly RouletteBetDescription Split_11_12;

		public static readonly RouletteBetDescription Split_12_15;

		public static readonly RouletteBetDescription Split_13_16;

		public static readonly RouletteBetDescription Split_13_14;

		public static readonly RouletteBetDescription Split_14_17;

		public static readonly RouletteBetDescription Split_14_15;

		public static readonly RouletteBetDescription Split_15_18;

		public static readonly RouletteBetDescription Split_16_19;

		public static readonly RouletteBetDescription Split_16_17;

		public static readonly RouletteBetDescription Split_17_20;

		public static readonly RouletteBetDescription Split_17_18;

		public static readonly RouletteBetDescription Split_18_21;

		public static readonly RouletteBetDescription Split_19_22;

		public static readonly RouletteBetDescription Split_19_20;

		public static readonly RouletteBetDescription Split_20_23;

		public static readonly RouletteBetDescription Split_20_21;

		public static readonly RouletteBetDescription Split_21_24;

		public static readonly RouletteBetDescription Split_22_25;

		public static readonly RouletteBetDescription Split_22_23;

		public static readonly RouletteBetDescription Split_23_26;

		public static readonly RouletteBetDescription Split_23_24;

		public static readonly RouletteBetDescription Split_24_27;

		public static readonly RouletteBetDescription Split_25_28;

		public static readonly RouletteBetDescription Split_25_26;

		public static readonly RouletteBetDescription Split_26_29;

		public static readonly RouletteBetDescription Split_26_27;

		public static readonly RouletteBetDescription Split_27_30;

		public static readonly RouletteBetDescription Split_28_31;

		public static readonly RouletteBetDescription Split_28_29;

		public static readonly RouletteBetDescription Split_29_32;

		public static readonly RouletteBetDescription Split_29_30;

		public static readonly RouletteBetDescription Split_30_33;

		public static readonly RouletteBetDescription Split_31_34;

		public static readonly RouletteBetDescription Split_31_32;

		public static readonly RouletteBetDescription Split_32_35;

		public static readonly RouletteBetDescription Split_32_33;

		public static readonly RouletteBetDescription Split_33_36;

		public static readonly RouletteBetDescription Split_34_35;

		public static readonly RouletteBetDescription Split_35_36;

		public static readonly RouletteBetDescription Street_1_3;

		public static readonly RouletteBetDescription Street_4_6;

		public static readonly RouletteBetDescription Street_7_9;

		public static readonly RouletteBetDescription Street_10_12;

		public static readonly RouletteBetDescription Street_13_15;

		public static readonly RouletteBetDescription Street_16_18;

		public static readonly RouletteBetDescription Street_19_21;

		public static readonly RouletteBetDescription Street_22_24;

		public static readonly RouletteBetDescription Street_25_27;

		public static readonly RouletteBetDescription Street_28_30;

		public static readonly RouletteBetDescription Street_31_33;

		public static readonly RouletteBetDescription Street_34_36;

		public static readonly RouletteBetDescription Basket_0_1_2;

		public static readonly RouletteBetDescription Basket_0_2_3;

		public static readonly RouletteBetDescription Corner_1_2_4_5;

		public static readonly RouletteBetDescription Corner_2_3_5_6;

		public static readonly RouletteBetDescription Corner_4_5_7_8;

		public static readonly RouletteBetDescription Corner_5_6_8_9;

		public static readonly RouletteBetDescription Corner_7_8_10_11;

		public static readonly RouletteBetDescription Corner_8_9_11_12;

		public static readonly RouletteBetDescription Corner_10_11_13_14;

		public static readonly RouletteBetDescription Corner_11_12_14_15;

		public static readonly RouletteBetDescription Corner_13_14_16_17;

		public static readonly RouletteBetDescription Corner_14_15_17_18;

		public static readonly RouletteBetDescription Corner_16_17_19_20;

		public static readonly RouletteBetDescription Corner_17_18_20_21;

		public static readonly RouletteBetDescription Corner_19_20_22_23;

		public static readonly RouletteBetDescription Corner_20_21_23_24;

		public static readonly RouletteBetDescription Corner_22_23_25_26;

		public static readonly RouletteBetDescription Corner_23_24_26_27;

		public static readonly RouletteBetDescription Corner_25_26_28_29;

		public static readonly RouletteBetDescription Corner_26_27_29_30;

		public static readonly RouletteBetDescription Corner_28_29_31_32;

		public static readonly RouletteBetDescription Corner_29_30_32_33;

		public static readonly RouletteBetDescription Corner_31_32_34_35;

		public static readonly RouletteBetDescription Corner_32_33_35_36;

		public static readonly RouletteBetDescription TopLine;

		public static readonly RouletteBetDescription SixLine_1_6;

		public static readonly RouletteBetDescription SixLine_4_9;

		public static readonly RouletteBetDescription SixLine_7_12;

		public static readonly RouletteBetDescription SixLine_10_15;

		public static readonly RouletteBetDescription SixLine_13_18;

		public static readonly RouletteBetDescription SixLine_16_21;

		public static readonly RouletteBetDescription SixLine_19_24;

		public static readonly RouletteBetDescription SixLine_22_27;

		public static readonly RouletteBetDescription SixLine_25_30;

		public static readonly RouletteBetDescription SixLine_28_33;

		public static readonly RouletteBetDescription SixLine_31_36;

		public static readonly RouletteBetDescription Dozen_1_12;

		public static readonly RouletteBetDescription Dozen_13_24;

		public static readonly RouletteBetDescription Dozen_25_36;

		public static readonly RouletteBetDescription Column1;

		public static readonly RouletteBetDescription Column2;

		public static readonly RouletteBetDescription Column3;

		public static readonly RouletteBetDescription Low;

		public static readonly RouletteBetDescription High;

		public static readonly RouletteBetDescription Red;

		public static readonly RouletteBetDescription Black;

		public static readonly RouletteBetDescription Odd;

		public static readonly RouletteBetDescription Even;

		public static ReadOnlyEnum<RouletteBetDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static Dictionary<int, RouletteBetDescription> StraightEnum
		{
			[CompilerGenerated]
			get
			{
				return _003CStraightEnum_003Ek__BackingField;
			}
		}

		public static Dictionary<ValueTuple<int, int>, RouletteBetDescription> SplitEnum
		{
			[CompilerGenerated]
			get
			{
				return _003CSplitEnum_003Ek__BackingField;
			}
		}

		public static Dictionary<int, RouletteBetDescription> StreetEnum
		{
			[CompilerGenerated]
			get
			{
				return _003CStreetEnum_003Ek__BackingField;
			}
		}

		public static Dictionary<ValueTuple<int, int, int>, RouletteBetDescription> BasketEnum
		{
			[CompilerGenerated]
			get
			{
				return _003CBasketEnum_003Ek__BackingField;
			}
		}

		public static Dictionary<ValueTuple<int, int, int, int>, RouletteBetDescription> CornerEnum
		{
			[CompilerGenerated]
			get
			{
				return _003CCornerEnum_003Ek__BackingField;
			}
		}

		public static Dictionary<int, RouletteBetDescription> SixLineEnum
		{
			[CompilerGenerated]
			get
			{
				return _003CSixLineEnum_003Ek__BackingField;
			}
		}

		public static Dictionary<int, RouletteBetDescription> DozenEnum
		{
			[CompilerGenerated]
			get
			{
				return _003CDozenEnum_003Ek__BackingField;
			}
		}

		private static RouletteBetDescription CreateStraight(int number)
		{
			return null;
		}

		private static RouletteBetDescription CreateSplit(int a, int b)
		{
			return null;
		}

		private static RouletteBetDescription CreateStreet(int first)
		{
			return null;
		}

		private static RouletteBetDescription CreateBasket(int a, int b, int c)
		{
			return null;
		}

		private static RouletteBetDescription CreateCorner(int a, int b, int c, int d)
		{
			return null;
		}

		private static RouletteBetDescription CreateSixLine(int first)
		{
			return null;
		}

		private static RouletteBetDescription CreateDozen(int idx)
		{
			return null;
		}

		private static RouletteBetDescription New(string id, RouletteBetType type)
		{
			return null;
		}
	}
}
