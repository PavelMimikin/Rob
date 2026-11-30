using System.Collections.Generic;
using Game.Shared.Models.Screens;

namespace Game.Global.Clan.ClanSearch
{
	public class ClanSearchDialogModel : ScreenModel
	{
		private readonly List<ClanPreviewModel> _fullPreviewModels;

		private readonly Dictionary<string, ClanPreviewModel> _previewModels;

		private ClanSearchFilter.ByParameters _lastParametersFilter;

		private ClanSearchFilter _filter;

		public IReadOnlyList<ClanPreviewModel> FullPreviewModels
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<string, ClanPreviewModel> PreviewModels
		{
			get
			{
				return null;
			}
		}

		public bool NeedRedrawList { get; set; }

		public string NeedSelectClanId { get; set; }

		public string SelectedClanId { get; set; }

		public bool IsRequestingClanList { get; set; }

		public string FilterName { get; set; }

		public bool IsSearching { get; set; }

		public void SetFullPreviews(IEnumerable<ClanPreviewModel> models)
		{
		}

		public bool TryGetFilter(out ClanSearchFilter filter)
		{
			filter = null;
			return false;
		}

		public bool TryGetLastParametersFilter(out ClanSearchFilter.ByParameters filter)
		{
			filter = null;
			return false;
		}

		public void SetPreviewsWithFilter(ClanSearchFilter filter, IEnumerable<ClanPreviewModel> previews)
		{
		}

		public void ClearAllFilters()
		{
		}
	}
}
