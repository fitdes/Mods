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
            HttpContextAccessor access = new HttpContextAccessor();
            switch (formtype)
            {
                case "engineConfig":
                    access.HttpContext.Session.Remove("engineConfig_engineNumber");
                    access.HttpContext.Session.Remove("engineConfig_description");
                    access.HttpContext.Session.Remove("engineConfig_project");
                    access.HttpContext.Session.Remove("engineConfig_location");
                    access.HttpContext.Session.Remove("engineConfig_engineType");
                    access.HttpContext.Session.Remove("engineConfig_cylinders");
                    access.HttpContext.Session.Remove("engineConfig_capacity");
                    access.HttpContext.Session.Remove("engineConfig_bore");
                    access.HttpContext.Session.Remove("engineConfig_stroke");
                    access.HttpContext.Session.Remove("engineConfig_crankOffset");
                    access.HttpContext.Session.Remove("engineConfig_rodLength");
                    access.HttpContext.Session.Remove("engineConfig_compressionRatio");
                    access.HttpContext.Session.Remove("engineConfig_crankThrow");
                    access.HttpContext.Session.Remove("engineConfig_pinOffset");
                    access.HttpContext.Session.Remove("engineConfig_oilManufacturer");
                    access.HttpContext.Session.Remove("engineConfig_oilType");
                    access.HttpContext.Session.Remove("engineConfig_oilGrade");
                    access.HttpContext.Session.Remove("engineConfig_cltType");
                    access.HttpContext.Session.Remove("engineConfig_cltRatio");
                    for (int i = 1; i <= 4; i++)
                    {
                        access.HttpContext.Session.Remove("engineConfig_boostType" + i);
                        access.HttpContext.Session.Remove("engineConfig_boostCust" + i);
                        access.HttpContext.Session.Remove("engineConfig_boostSn" + i);
                        access.HttpContext.Session.Remove("engineConfig_boostLoc" + i);
                    }
                    access.HttpContext.Session.Remove("engineConfig_boostNo");
					access.HttpContext.Session.Remove("engineConfig_engList");
					access.HttpContext.Session.Remove("engineConfig_turbList");
					break;
                default:
                    break;
            }
        }
		public void FormArea(string formType, string area)
		{
			HttpContextAccessor access = new HttpContextAccessor();
			switch (formType)
			{
				case "engineConfig":
					switch (area)
					{
						case "boost":
							for (int i = 1; i <= 4; i++)
							{
								access.HttpContext.Session.Remove("engineConfig_boostType" + i);
								access.HttpContext.Session.Remove("engineConfig_boostCust" + i);
								access.HttpContext.Session.Remove("engineConfig_boostSn" + i);
								access.HttpContext.Session.Remove("engineConfig_boostLoc" + i);
							}
							access.HttpContext.Session.Remove("engineConfig_boostNo");
							break;
					}
					break;
			}
		}
    }
}