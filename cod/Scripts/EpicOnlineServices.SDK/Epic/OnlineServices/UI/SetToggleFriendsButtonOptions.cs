using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI
{
	public struct SetToggleFriendsButtonOptions
	{
		public InputStateButtonFlags ButtonCombination
		{
			[IsReadOnly]
			get;
			set; }
	}
}
