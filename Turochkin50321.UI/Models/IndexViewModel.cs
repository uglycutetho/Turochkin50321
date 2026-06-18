using Microsoft.AspNetCore.Mvc.Rendering;

namespace Turochkin50321.UI.Models
{
    public class IndexViewModel
    {
        public int SelectedId { get; set; }

        public SelectList Items { get; set; }
    }
}