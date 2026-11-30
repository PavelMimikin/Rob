using Core;
using Models.References.Ban;
using UI;
using UnityEngine;

namespace Game.Global.Ban
{
	public class BanReasonViewDescriptions : ViewDescriptions<BanReasonDescription, BanReasonViewDescription>
	{
		[field: SerializeField]
		public Text<long, string>.ReadOnly Description { get; private set; }
	}
}
