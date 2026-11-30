using System.Collections.Generic;
using Game.Shared.Models.Screens;
using UnityEngine.Localization;

namespace Game.Global.ProcessingDialog
{
	public class ProcessingScreenModel : ScreenModel
	{
		private readonly HashSet<ProcessingKey> _requests;

		public LocalizedString Description { get; private set; }

		public bool HasRequests
		{
			get
			{
				return false;
			}
		}

		public void Add(ProcessingKey key, LocalizedString description)
		{
		}

		public void Remove(ProcessingKey key)
		{
		}

		public bool Has(ProcessingKey key)
		{
			return false;
		}
	}
}
