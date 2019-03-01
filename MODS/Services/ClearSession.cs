using Microsoft.AspNetCore.Http;

namespace MODS.Services
{
    public class ClearSession
    {
        public void Table(string tabletype) //method to clear session variables used to sort/filter tables
        {
            HttpContextAccessor Access = new HttpContextAccessor(); //need to define an accessor for session when not in pagemodel
            switch (tabletype)
            {
                case "engineconfig_updatefilter":
                    Access.HttpContext.Session.Remove("engineconfig_entermenu_updatefilter");
                    Access.HttpContext.Session.Remove("engineconfig_entermenu_updatefilters");
                    Access.HttpContext.Session.Remove("engineconfig_entermenu_updatefilterdisplay");
                    break;
                case "engineconfig_editfilter":
                    Access.HttpContext.Session.Remove("engineconfig_entermenu_editfilter");
                    Access.HttpContext.Session.Remove("engineconfig_entermenu_editfilters");
                    Access.HttpContext.Session.Remove("engineconfig_entermenu_editfilterdisplay");
                    break;
                case "engineconfig_viewsort":
                    Access.HttpContext.Session.Remove("engineconfig_viewmenu_sort");
                    Access.HttpContext.Session.Remove("engineconfig_viewmenu_sorts");
                    Access.HttpContext.Session.Remove("engineconfig_viewmenu_sortdisplay");
                    break;
                case "engineconfig_viewfilter":
                    Access.HttpContext.Session.Remove("engineconfig_viewmenu_filter");
                    Access.HttpContext.Session.Remove("engineconfig_viewmenu_filters");
                    Access.HttpContext.Session.Remove("engineconfig_viewmenu_filterdisplay");
                    break;
                default:
                    break;
            }
        }
        public void Form(string formtype)  //clear variables --> no data loads into forms
        {
            HttpContextAccessor Access = new HttpContextAccessor();
            switch (formtype)
            {
                case "engineconfig":
                    break;
                default:
                    break;
            }
        }
    }
}