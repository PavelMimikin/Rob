using System;
using System.Collections.Generic;

namespace Game.Global
{
	public class PresentationModel
	{
		public readonly HashSet<Func<bool>> ActivePresentations;

		public bool HasActivePresentation
		{
			get
			{
				return false;
			}
		}
	}
}
