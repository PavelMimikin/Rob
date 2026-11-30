using System;
using ClientCore.Auth;

namespace Game.Start
{
	[Serializable]
	public class AuthorizationSetup
	{
		public string Name;

		public AuthorizeOptions AuthorizeOptions;

		public DevelopOptions DevelopOptions;
	}
}
