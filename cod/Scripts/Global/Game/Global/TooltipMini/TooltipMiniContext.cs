using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.DefenseBlock;
using UnityEngine.Localization;

namespace Game.Global.TooltipMini
{
	public abstract class TooltipMiniContext : IEquatable<TooltipMiniContext>
	{
		public class Description : TooltipMiniContext, IEquatable<Description>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public LocalizedString Title { get; set; }

			public LocalizedString Value { get; set; }

			public DescriptionState State { get; set; }

			public Description(LocalizedString Title, LocalizedString Value, DescriptionState State = DescriptionState.Default)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Description left, Description right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Description left, Description right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(TooltipMiniContext other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Description other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Description([System.Runtime.CompilerServices.Nullable(1)] Description original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out LocalizedString Title, out LocalizedString Value, out DescriptionState State)
			{
				Title = null;
				Value = null;
				State = default(DescriptionState);
			}
		}

		public class TwoDescription : TooltipMiniContext, IEquatable<TwoDescription>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public LocalizedString Title { get; set; }

			public LocalizedString Desc { get; set; }

			public DescriptionState State { get; set; }

			public LocalizedString Desc2 { get; set; }

			public DescriptionState State2 { get; set; }

			public TwoDescription(LocalizedString Title, LocalizedString Desc, DescriptionState State, LocalizedString Desc2, DescriptionState State2)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(TwoDescription left, TwoDescription right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(TwoDescription left, TwoDescription right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(TooltipMiniContext other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(TwoDescription other)
			{
				return false;
			}

			[CompilerGenerated]
			protected TwoDescription([System.Runtime.CompilerServices.Nullable(1)] TwoDescription original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out LocalizedString Title, out LocalizedString Desc, out DescriptionState State, out LocalizedString Desc2, out DescriptionState State2)
			{
				Title = null;
				Desc = null;
				State = default(DescriptionState);
				Desc2 = null;
				State2 = default(DescriptionState);
			}
		}

		public class DescriptionProtection : TooltipMiniContext, IEquatable<DescriptionProtection>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public LocalizedString Title { get; set; }

			public LocalizedString Info { get; set; }

			public LocalizedString BasicProtection { get; set; }

			public LocalizedString AdditionalProtection { get; set; }

			public LocalizedString BuildingProtection { get; set; }

			public DefenseBlockPrivateModel Block { get; set; }

			public int BuildingProtectionValue { get; set; }

			public DescriptionState State { get; set; }

			public DescriptionProtection(LocalizedString Title, LocalizedString Info, LocalizedString BasicProtection, LocalizedString AdditionalProtection, LocalizedString BuildingProtection, DefenseBlockPrivateModel Block, int BuildingProtectionValue, DescriptionState State = DescriptionState.Default)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(DescriptionProtection left, DescriptionProtection right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(DescriptionProtection left, DescriptionProtection right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(TooltipMiniContext other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(DescriptionProtection other)
			{
				return false;
			}

			[CompilerGenerated]
			protected DescriptionProtection([System.Runtime.CompilerServices.Nullable(1)] DescriptionProtection original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out LocalizedString Title, out LocalizedString Info, out LocalizedString BasicProtection, out LocalizedString AdditionalProtection, out LocalizedString BuildingProtection, out DefenseBlockPrivateModel Block, out int BuildingProtectionValue, out DescriptionState State)
			{
				Title = null;
				Info = null;
				BasicProtection = null;
				AdditionalProtection = null;
				BuildingProtection = null;
				Block = null;
				BuildingProtectionValue = default(int);
				State = default(DescriptionState);
			}
		}

		public class TripleDescriptionLabels : TooltipMiniContext, IEquatable<TripleDescriptionLabels>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public LocalizedString Title { get; set; }

			[TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })]
			[field: TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })]
			public ValueTuple<string, string, bool>[] Descriptions
			{
				get; [param: TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })]
				set;
			}

			public LocalizedString Title2 { get; set; }

			[TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })]
			[field: TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })]
			public ValueTuple<string, string, bool>[] Descriptions2
			{
				get; [param: TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })]
				set;
			}

			public LocalizedString Title3 { get; set; }

			[TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })]
			[field: TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })]
			public ValueTuple<string, string, bool>[] Descriptions3
			{
				get; [param: TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })]
				set;
			}

			public TripleDescriptionLabels(LocalizedString Title, [TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })] ValueTuple<string, string, bool>[] Descriptions, LocalizedString Title2, [TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })] ValueTuple<string, string, bool>[] Descriptions2, LocalizedString Title3, [TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })] ValueTuple<string, string, bool>[] Descriptions3)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(TripleDescriptionLabels left, TripleDescriptionLabels right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(TripleDescriptionLabels left, TripleDescriptionLabels right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(TooltipMiniContext other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(TripleDescriptionLabels other)
			{
				return false;
			}

			[CompilerGenerated]
			protected TripleDescriptionLabels([System.Runtime.CompilerServices.Nullable(1)] TripleDescriptionLabels original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out LocalizedString Title, [TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })] out ValueTuple<string, string, bool>[] Descriptions, out LocalizedString Title2, [TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })] out ValueTuple<string, string, bool>[] Descriptions2, out LocalizedString Title3, [TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })] out ValueTuple<string, string, bool>[] Descriptions3)
			{
				Title = null;
				Descriptions = null;
				Title2 = null;
				Descriptions2 = null;
				Title3 = null;
				Descriptions3 = null;
			}
		}

		public class Stats : TooltipMiniContext, IEquatable<Stats>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public LocalizedString TitleLabel { get; set; }

			public LocalizedString DescriptionLabel { get; set; }

			public DescriptionState State { get; set; }

			[TupleElementNames(new string[] { "statName", "statValue" })]
			[field: TupleElementNames(new string[] { "statName", "statValue" })]
			public List<ValueTuple<LocalizedString, string>> StatsInfo
			{
				get; [param: TupleElementNames(new string[] { "statName", "statValue" })]
				set;
			}

			public Stats(LocalizedString TitleLabel, LocalizedString DescriptionLabel, DescriptionState State, [TupleElementNames(new string[] { "statName", "statValue" })] List<ValueTuple<LocalizedString, string>> StatsInfo)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Stats left, Stats right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Stats left, Stats right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(TooltipMiniContext other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Stats other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Stats([System.Runtime.CompilerServices.Nullable(1)] Stats original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out LocalizedString TitleLabel, out LocalizedString DescriptionLabel, out DescriptionState State, [TupleElementNames(new string[] { "statName", "statValue" })] out List<ValueTuple<LocalizedString, string>> StatsInfo)
			{
				TitleLabel = null;
				DescriptionLabel = null;
				State = default(DescriptionState);
				StatsInfo = null;
			}
		}

		public class CurrencyExchange : TooltipMiniContext, IEquatable<CurrencyExchange>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public LocalizedString BuyTitle { get; set; }

			[TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })]
			[field: TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })]
			public ValueTuple<string, string, bool>[] BuyDescriptions
			{
				get; [param: TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })]
				set;
			}

			public LocalizedString SellTitle { get; set; }

			[TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })]
			[field: TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })]
			public ValueTuple<string, string, bool>[] SellDescriptions
			{
				get; [param: TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })]
				set;
			}

			public DescriptionState State { get; set; }

			public CurrencyExchange(LocalizedString BuyTitle, [TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })] ValueTuple<string, string, bool>[] BuyDescriptions, LocalizedString SellTitle, [TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })] ValueTuple<string, string, bool>[] SellDescriptions, DescriptionState State = DescriptionState.White)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CurrencyExchange left, CurrencyExchange right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CurrencyExchange left, CurrencyExchange right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(TooltipMiniContext other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CurrencyExchange other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CurrencyExchange([System.Runtime.CompilerServices.Nullable(1)] CurrencyExchange original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out LocalizedString BuyTitle, [TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })] out ValueTuple<string, string, bool>[] BuyDescriptions, out LocalizedString SellTitle, [TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })] out ValueTuple<string, string, bool>[] SellDescriptions, out DescriptionState State)
			{
				BuyTitle = null;
				BuyDescriptions = null;
				SellTitle = null;
				SellDescriptions = null;
				State = default(DescriptionState);
			}
		}

		public class BuyerBonus : TooltipMiniContext, IEquatable<BuyerBonus>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public LocalizedString DescriptionLabel { get; set; }

			public DescriptionState State { get; set; }

			[TupleElementNames(new string[] { "levelNumber", "percentValue", "isSelect" })]
			[field: TupleElementNames(new string[] { "levelNumber", "percentValue", "isSelect" })]
			public List<ValueTuple<string, string, bool>> BuyerBonusesInfo
			{
				get; [param: TupleElementNames(new string[] { "levelNumber", "percentValue", "isSelect" })]
				private set;
			}

			public BuyerBonus(LocalizedString DescriptionLabel, DescriptionState State)
				: base(null)
			{
			}

			public void SetBuyerBonusesInfo([TupleElementNames(new string[] { "levelNumber", "percentValue", "isSelect" })] List<ValueTuple<string, string, bool>> buyerBonusesInfo)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(BuyerBonus left, BuyerBonus right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(BuyerBonus left, BuyerBonus right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(TooltipMiniContext other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(BuyerBonus other)
			{
				return false;
			}

			[CompilerGenerated]
			protected BuyerBonus([System.Runtime.CompilerServices.Nullable(1)] BuyerBonus original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out LocalizedString DescriptionLabel, out DescriptionState State)
			{
				DescriptionLabel = null;
				State = default(DescriptionState);
			}
		}

		public enum DescriptionState
		{
			Default = 0,
			White = 1
		}

		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(TooltipMiniContext left, TooltipMiniContext right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(TooltipMiniContext left, TooltipMiniContext right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(TooltipMiniContext other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TooltipMiniContext([System.Runtime.CompilerServices.Nullable(1)] TooltipMiniContext original)
		{
		}

		protected TooltipMiniContext()
		{
		}
	}
}
