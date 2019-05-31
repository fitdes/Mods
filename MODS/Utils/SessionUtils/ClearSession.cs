using Microsoft.AspNetCore.Http;

namespace MODS.Utils.SessionUtils
{
    public static class ClearSession
    {
        public static void Table(string tabletype) //method to clear session variables used to sort/filter tables
        {
            HttpContextAccessor Access = new HttpContextAccessor(); //need to define an accessor for session when not in pagemodel
            switch (tabletype)
            {
                case "engineconfig_updatefilter":
                    Access.HttpContext.Session.Remove("engineConfig_enterMenuUpdateFilter_applied");
                    Access.HttpContext.Session.Remove("engineConfig_enterMenuUpdateFilters");
                    Access.HttpContext.Session.Remove("engineConfig_enterMenuUpdateFilterString");
                    break;
                case "engineconfig_editfilter":
					Access.HttpContext.Session.Remove("engineConfig_enterMenuEditFilter_applied");
					Access.HttpContext.Session.Remove("engineConfig_enterMenuEditFilters");
					Access.HttpContext.Session.Remove("engineConfig_enterMenuEditFilterString");
					break;
                case "engineconfig_viewsort":
					Access.HttpContext.Session.Remove("engineConfig_viewMenuSort_applied");
					Access.HttpContext.Session.Remove("engineConfig_viewMenuSorts");
					Access.HttpContext.Session.Remove("engineConfig_viewMenuSortString");
					break;
                case "engineconfig_viewfilter":
					Access.HttpContext.Session.Remove("engineConfig_viewMenuFilter_applied");
					Access.HttpContext.Session.Remove("engineConfig_viewMenuFilters");
					Access.HttpContext.Session.Remove("engineConfig_viewMenuFilterString");
					break;
                default:
                    break;
            }
        }
        public static void Form(string formtype)  //clear variables --> no data loads into forms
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
                    access.HttpContext.Session.Remove("engineConfig_coolantType");
                    access.HttpContext.Session.Remove("engineConfig_coolantRatio");
                    for (int i = 1; i <= 4; i++)
                    {
                        access.HttpContext.Session.Remove("engineConfig_boost_type" + i);
                        access.HttpContext.Session.Remove("engineConfig_boost_manufacturer" + i);
                        access.HttpContext.Session.Remove("engineConfig_boost_customerPartNo" + i);
                        access.HttpContext.Session.Remove("engineConfig_boost_serialNo" + i);
						access.HttpContext.Session.Remove("engineConfig_boost_location" + i);
						access.HttpContext.Session.Remove("engineConfig_head_manufacturer" + i);
						access.HttpContext.Session.Remove("engineConfig_head_partNo" + i);
						access.HttpContext.Session.Remove("engineConfig_head_serialNo" + i);
						access.HttpContext.Session.Remove("engineConfig_head_location" + i);
						access.HttpContext.Session.Remove("engineConfig_cam_type" + i);
						access.HttpContext.Session.Remove("engineConfig_cam_partNo" + i);
						access.HttpContext.Session.Remove("engineConfig_cam_serialNo" + i);
						access.HttpContext.Session.Remove("engineConfig_cam_mop" + i);
						access.HttpContext.Session.Remove("engineConfig_cam_location" + i);
					}
					for (int i = 1; i <= 12; i++)
					{
						access.HttpContext.Session.Remove("engineConfig_piston_manufacturer" + i);
						access.HttpContext.Session.Remove("engineConfig_piston_partNo" + i);
						access.HttpContext.Session.Remove("engineConfig_piston_serialNo" + i);
						access.HttpContext.Session.Remove("engineConfig_piston_location" + i);
					}
					access.HttpContext.Session.Remove("engineConfig_injector_type");
					for (int i = 1; i <= 24; i++)
					{
						access.HttpContext.Session.Remove("engineConfig_injector_manufacturer" + i);
						access.HttpContext.Session.Remove("engineConfig_injector_partNo" + i);
						access.HttpContext.Session.Remove("engineConfig_injector_serialNo" + i);
						access.HttpContext.Session.Remove("engineConfig_injector_location" + i);
					}
					access.HttpContext.Session.Remove("engineConfig_engineId");
					access.HttpContext.Session.Remove("engineConfig_oilId");
					access.HttpContext.Session.Remove("engineConfig_coolantId");
					access.HttpContext.Session.Remove("engineConfig_turbConfigId");
					access.HttpContext.Session.Remove("engineConfig_camConfigId");
					access.HttpContext.Session.Remove("engineConfig_headConfigId");
					access.HttpContext.Session.Remove("engineConfig_injConfigId");
					access.HttpContext.Session.Remove("engineConfig_pistonConfigId");
					break;
				case "newBoost":
					access.HttpContext.Session.Remove("newBoost_boostingType");
					access.HttpContext.Session.Remove("newBoost_manufacturer");
					access.HttpContext.Session.Remove("newBoost_customerPn");
					access.HttpContext.Session.Remove("newBoost_manufacturerPn");
					access.HttpContext.Session.Remove("newBoost_serialNo");
					break;
				case "newCam":
					access.HttpContext.Session.Remove("newCam_camType");
					access.HttpContext.Session.Remove("newCam_description");
					access.HttpContext.Session.Remove("newCam_partNo");
					access.HttpContext.Session.Remove("newCam_serialNo");
					access.HttpContext.Session.Remove("newCam_duration");
					access.HttpContext.Session.Remove("newCam_maxLift");
					access.HttpContext.Session.Remove("newCam_profile");
					break;
				case "newHead":
					access.HttpContext.Session.Remove("newHead_manufacturer");
					access.HttpContext.Session.Remove("newHead_description");
					access.HttpContext.Session.Remove("newHead_partNo");
					access.HttpContext.Session.Remove("newHead_serialNo");
					for (int i = 1; i <= 12; i++)
					{
						access.HttpContext.Session.Remove("newHead_chamberVol" + i);
					}
					break;
				default:
                    break;
            }
        }
    }
}