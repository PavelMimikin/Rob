using UnityEngine;

namespace Game.Global.SkinCenter.Context
{
	public interface ISkinCenterColorContext : ISkinCenterSelectableContext
	{
		Color Color { get; }

		bool Selected { get; }

		bool Confirmed { get; }
	}
}
