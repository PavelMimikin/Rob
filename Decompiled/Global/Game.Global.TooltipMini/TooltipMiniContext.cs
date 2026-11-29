using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.DefenseBlock;
using UnityEngine.Localization;

namespace Game.Global.TooltipMini;

public abstract record TooltipMiniContext
{
	public record Description(LocalizedString Title, LocalizedString Value, DescriptionState State = DescriptionState.Default) : TooltipMiniContext(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public LocalizedString Title { get; set; }

		public LocalizedString Value { get; set; }

		public DescriptionState State { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(Description? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Description(Description original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out LocalizedString Title, out LocalizedString Value, out DescriptionState State)
		{
			Title = null;
			Value = null;
			State = default;
		}
	}

	public record TwoDescription(LocalizedString Title, LocalizedString Desc, DescriptionState State, LocalizedString Desc2, DescriptionState State2) : TooltipMiniContext(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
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

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(TwoDescription? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TwoDescription(TwoDescription original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out LocalizedString Title, out LocalizedString Desc, out DescriptionState State, out LocalizedString Desc2, out DescriptionState State2)
		{
			Title = null;
			Desc = null;
			State = default;
			Desc2 = null;
			State2 = default;
		}
	}

	public record DescriptionProtection(LocalizedString Title, LocalizedString Info, LocalizedString BasicProtection, LocalizedString AdditionalProtection, LocalizedString BuildingProtection, DefenseBlockPrivateModel Block, int BuildingProtectionValue, DescriptionState State = DescriptionState.Default) : TooltipMiniContext(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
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

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(DescriptionProtection? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected DescriptionProtection(DescriptionProtection original)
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
			BuildingProtectionValue = default;
			State = default;
		}
	}

	public record TripleDescriptionLabels(LocalizedString Title, (string leftDescription, string rightDescription, bool isEnable)[] Descriptions, LocalizedString Title2, (string leftDescription, string rightDescription, bool isEnable)[] Descriptions2, LocalizedString Title3, (string leftDescription, string rightDescription, bool isEnable)[] Descriptions3) : TooltipMiniContext(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public LocalizedString Title { get; set; }

		public (string leftDescription, string rightDescription, bool isEnable)[] Descriptions { get; set; }

		public LocalizedString Title2 { get; set; }

		public (string leftDescription, string rightDescription, bool isEnable)[] Descriptions2 { get; set; }

		public LocalizedString Title3 { get; set; }

		public (string leftDescription, string rightDescription, bool isEnable)[] Descriptions3 { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(TripleDescriptionLabels? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TripleDescriptionLabels(TripleDescriptionLabels original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out LocalizedString Title, out (string leftDescription, string rightDescription, bool isEnable)[] Descriptions, out LocalizedString Title2, out (string leftDescription, string rightDescription, bool isEnable)[] Descriptions2, out LocalizedString Title3, out (string leftDescription, string rightDescription, bool isEnable)[] Descriptions3)
		{
			Title = null;
			Descriptions = null;
			Title2 = null;
			Descriptions2 = null;
			Title3 = null;
			Descriptions3 = null;
		}
	}

	public record Stats(LocalizedString TitleLabel, LocalizedString DescriptionLabel, DescriptionState State, List<(LocalizedString statName, string statValue)> StatsInfo) : TooltipMiniContext(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public LocalizedString TitleLabel { get; set; }

		public LocalizedString DescriptionLabel { get; set; }

		public DescriptionState State { get; set; }

		public List<(LocalizedString statName, string statValue)> StatsInfo { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(Stats? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Stats(Stats original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out LocalizedString TitleLabel, out LocalizedString DescriptionLabel, out DescriptionState State, out List<(LocalizedString statName, string statValue)> StatsInfo)
		{
			TitleLabel = null;
			DescriptionLabel = null;
			State = default;
			StatsInfo = null;
		}
	}

	public record CurrencyExchange(LocalizedString BuyTitle, (string leftDescription, string rightDescription, bool isEnable)[] BuyDescriptions, LocalizedString SellTitle, (string leftDescription, string rightDescription, bool isEnable)[] SellDescriptions, DescriptionState State = DescriptionState.White) : TooltipMiniContext(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public LocalizedString BuyTitle { get; set; }

		public (string leftDescription, string rightDescription, bool isEnable)[] BuyDescriptions { get; set; }

		public LocalizedString SellTitle { get; set; }

		public (string leftDescription, string rightDescription, bool isEnable)[] SellDescriptions { get; set; }

		public DescriptionState State { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(CurrencyExchange? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CurrencyExchange(CurrencyExchange original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out LocalizedString BuyTitle, out (string leftDescription, string rightDescription, bool isEnable)[] BuyDescriptions, out LocalizedString SellTitle, out (string leftDescription, string rightDescription, bool isEnable)[] SellDescriptions, out DescriptionState State)
		{
			BuyTitle = null;
			BuyDescriptions = null;
			SellTitle = null;
			SellDescriptions = null;
			State = default;
		}
	}

	public record BuyerBonus(LocalizedString DescriptionLabel, DescriptionState State) : TooltipMiniContext(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public LocalizedString DescriptionLabel { get; set; }

		public DescriptionState State { get; set; }

		public List<(string levelNumber, string percentValue, bool isSelect)> BuyerBonusesInfo { get; private set; }

		public void SetBuyerBonusesInfo(List<(string levelNumber, string percentValue, bool isSelect)> buyerBonusesInfo)
		{
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(BuyerBonus? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected BuyerBonus(BuyerBonus original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out LocalizedString DescriptionLabel, out DescriptionState State)
		{
			DescriptionLabel = null;
			State = default;
		}
	}

	public enum DescriptionState
	{
		Default,
		White
	}

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	public virtual bool Equals(TooltipMiniContext? other)
	{
		return false;
	}
}
