using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI
{
	public struct SetToggleFriendsKeyOptions
	{
		public KeyCombination KeyCombination
		{
			[IsReadOnly]
			get;
			set; }
	}
}
