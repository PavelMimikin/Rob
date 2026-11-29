using System;
using System.Runtime.CompilerServices;
using System.Text;
using UI;

namespace Game.Global.ModalDialog.TransferCoin;

public record ModalTransferCoinModel() : ModalComponentModel(null)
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

	public bool IsFocused { get; set; }

	public int Value { get; set; }

	public IText Error { get; set; }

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
	public virtual bool Equals(ModalTransferCoinModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ModalTransferCoinModel(ModalTransferCoinModel original)
		: base(null)
	{
	}
}
