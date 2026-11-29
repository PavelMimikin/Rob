using System;
using System.Reflection.Emit;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

internal struct ArgumentField
{
	private readonly int i = 0;

	private readonly bool @ref = false;

	private readonly ILGenerator il = null;

	public ArgumentField(ILGenerator il, int i, bool @ref = false)
	{
	}

	public ArgumentField(ILGenerator il, int i, Type type)
	{
	}

	public void EmitLoad()
	{
	}

	public void EmitLdarg()
	{
	}

	public void EmitLdarga()
	{
	}

	public void EmitStore()
	{
	}
}
