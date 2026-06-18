using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.AspNetCore.Routing;
using System.Text.Encodings.Web;

namespace Turochkin50321.UI.TagHelpers
{
    public class AdminPagerTagHelper : TagHelper
    {
        private readonly LinkGenerator _linkGenerator;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public AdminPagerTagHelper(
            LinkGenerator linkGenerator,
            IHttpContextAccessor httpContextAccessor)
        {
            _linkGenerator = linkGenerator;
            _httpContextAccessor = httpContextAccessor;
        }

        public int PageCurrent { get; set; }
        public int PageTotal { get; set; }
        public string Action { get; set; } = "Index";
        public string Controller { get; set; } = "Product";
        public string? Category { get; set; }

        private int Prev => PageCurrent == 1 ? 1 : PageCurrent - 1;
        private int Next => PageCurrent == PageTotal ? PageTotal : PageCurrent + 1;

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "nav";
            output.Attributes.SetAttribute("aria-label", "Page navigation");

            var ul = new TagBuilder("ul");
            ul.AddCssClass("pagination justify-content-center");

            ul.InnerHtml.AppendHtml(CreateItem("&laquo;", Prev));

            for (int i = 1; i <= PageTotal; i++)
            {
                ul.InnerHtml.AppendHtml(CreateItem(i.ToString(), i));
            }

            ul.InnerHtml.AppendHtml(CreateItem("&raquo;", Next));

            output.Content.AppendHtml(ul);
        }

        private TagBuilder CreateItem(string text, int pageNo)
        {
            var li = new TagBuilder("li");
            li.AddCssClass("page-item");

            if (pageNo == PageCurrent && text == pageNo.ToString())
                li.AddCssClass("active");

            var a = new TagBuilder("a");
            a.AddCssClass("page-link");

            //var url = _linkGenerator.GetPathByAction(
            //    _httpContextAccessor.HttpContext!,
            //    Action,
            //    Controller,
            //    new
            //    {
            //        pageNo = pageNo,
            //        category = Category
            //    });
            var url = _linkGenerator.GetPathByPage(
                _httpContextAccessor.HttpContext!,
                page: "/Index",
                values: new
                {
                    pageNo = pageNo
                });
            
            

            a.Attributes["href"] = url;
            a.InnerHtml.SetHtmlContent(text);

            li.InnerHtml.AppendHtml(a);

            return li;
        }
    }
}
