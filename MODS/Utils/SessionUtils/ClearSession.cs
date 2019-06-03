using Microsoft.AspNetCore.Http;

namespace MODS.Utils.SessionUtils
{
    public static class ClearSession
    {
        public static void Table(string tabletype) //method to clear session variables used to sort/filter tables
		{
			HttpContextAccessor http = new HttpContextAccessor();
			switch (tabletype)
			{
				case "engineconfig_updatefilter":
					http.HttpContext.Session.Remove("engineConfig_enterMenuUpdateFilter_applied");
					http.HttpContext.Session.Remove("engineConfig_enterMenuUpdateFilters");
					http.HttpContext.Session.Remove("engineConfig_enterMenuUpdateFilterString");
					break;
				case "engineconfig_editfilter":
					http.HttpContext.Session.Remove("engineConfig_enterMenuEditFilter_applied");
					http.HttpContext.Session.Remove("engineConfig_enterMenuEditFilters");
					http.HttpContext.Session.Remove("engineConfig_enterMenuEditFilterString");
					break;
				case "engineconfig_viewsort":
					http.HttpContext.Session.Remove("engineConfig_viewMenuSort_applied");
					http.HttpContext.Session.Remove("engineConfig_viewMenuSorts");
					http.HttpContext.Session.Remove("engineConfig_viewMenuSortString");
					break;
				case "engineconfig_viewfilter":
					http.HttpContext.Session.Remove("engineConfig_viewMenuFilter_applied");
					http.HttpContext.Session.Remove("engineConfig_viewMenuFilters");
					http.HttpContext.Session.Remove("engineConfig_viewMenuFilterString");
					break;
				default:
					break;
			}
		}

		private static HttpContextAccessor NewMethod()
		{
			return new HttpContextAccessor();
			//need to define an accessor for session when not in pagemodel
		}

		public static void Form(string formtype)  //clear variables --> no data loads into forms
        {
            HttpContextAccessor http = new HttpContextAccessor();
            switch (formtype)
            {
                case "engineConfig":
                    http.HttpContext.Session.Remove("engineConfig_engineNumber");
                    http.HttpContext.Session.Remove("engineConfig_description");
                    http.HttpContext.Session.Remove("engineConfig_project");
                    http.HttpContext.Session.Remove("engineConfig_location");
                    http.HttpContext.Session.Remove("engineConfig_engineType");
                    http.HttpContext.Session.Remove("engineConfig_cylinders");
                    http.HttpContext.Session.Remove("engineConfig_capacity");
                    http.HttpContext.Session.Remove("engineConfig_bore");
                    http.HttpContext.Session.Remove("engineConfig_stroke");
                    http.HttpContext.Session.Remove("engineConfig_crankOffset");
                    http.HttpContext.Session.Remove("engineConfig_rodLength");
                    http.HttpContext.Session.Remove("engineConfig_compressionRatio");
                    http.HttpContext.Session.Remove("engineConfig_crankThrow");
                    http.HttpContext.Session.Remove("engineConfig_pinOffset");
                    http.HttpContext.Session.Remove("engineConfig_oilManufacturer");
                    http.HttpContext.Session.Remove("engineConfig_oilType");
                    http.HttpContext.Session.Remove("engineConfig_oilGrade");
                    http.HttpContext.Session.Remove("engineConfig_coolantType");
                    http.HttpContext.Session.Remove("engineConfig_coolantRatio");
                    for (int i = 1; i <= 4; i++)
                    {
                        http.HttpContext.Session.Remove("engineConfig_boost_type" + i);
                        http.HttpContext.Session.Remove("engineConfig_boost_manufacturer" + i);
                        http.HttpContext.Session.Remove("engineConfig_boost_customerPartNo" + i);
                        http.HttpContext.Session.Remove("engineConfig_boost_serialNo" + i);
						http.HttpContext.Session.Remove("engineConfig_boost_location" + i);
						http.HttpContext.Session.Remove("engineConfig_head_manufacturer" + i);
						http.HttpContext.Session.Remove("engineConfig_head_partNo" + i);
						http.HttpContext.Session.Remove("engineConfig_head_serialNo" + i);
						http.HttpContext.Session.Remove("engineConfig_head_location" + i);
						http.HttpContext.Session.Remove("engineConfig_cam_type" + i);
						http.HttpContext.Session.Remove("engineConfig_cam_partNo" + i);
						http.HttpContext.Session.Remove("engineConfig_cam_serialNo" + i);
						http.HttpContext.Session.Remove("engineConfig_cam_mop" + i);
						http.HttpContext.Session.Remove("engineConfig_cam_location" + i);
					}
					for (int i = 1; i <= 12; i++)
					{
						http.HttpContext.Session.Remove("engineConfig_piston_manufacturer" + i);
						http.HttpContext.Session.Remove("engineConfig_piston_partNo" + i);
						http.HttpContext.Session.Remove("engineConfig_piston_serialNo" + i);
						http.HttpContext.Session.Remove("engineConfig_piston_location" + i);
					}
					http.HttpContext.Session.Remove("engineConfig_injector_type");
					for (int i = 1; i <= 24; i++)
					{
						http.HttpContext.Session.Remove("engineConfig_injector_manufacturer" + i);
						http.HttpContext.Session.Remove("engineConfig_injector_partNo" + i);
						http.HttpContext.Session.Remove("engineConfig_injector_serialNo" + i);
						http.HttpContext.Session.Remove("engineConfig_injector_location" + i);
					}
					http.HttpContext.Session.Remove("engineConfig_engineId");
					http.HttpContext.Session.Remove("engineConfig_oilId");
					http.HttpContext.Session.Remove("engineConfig_coolantId");
					http.HttpContext.Session.Remove("engineConfig_turbConfigId");
					http.HttpContext.Session.Remove("engineConfig_camConfigId");
					http.HttpContext.Session.Remove("engineConfig_headConfigId");
					http.HttpContext.Session.Remove("engineConfig_injConfigId");
					http.HttpContext.Session.Remove("engineConfig_pistonConfigId");
					break;
				case "newBoost":
					http.HttpContext.Session.Remove("newBoost_boostingType");
					http.HttpContext.Session.Remove("newBoost_manufacturer");
					http.HttpContext.Session.Remove("newBoost_customerPn");
					http.HttpContext.Session.Remove("newBoost_manufacturerPn");
					http.HttpContext.Session.Remove("newBoost_serialNo");
					break;
				case "newCam":
					http.HttpContext.Session.Remove("newCam_camType");
					http.HttpContext.Session.Remove("newCam_description");
					http.HttpContext.Session.Remove("newCam_partNo");
					http.HttpContext.Session.Remove("newCam_serialNo");
					http.HttpContext.Session.Remove("newCam_duration");
					http.HttpContext.Session.Remove("newCam_maxLift");
					http.HttpContext.Session.Remove("newCam_profile");
					break;
				case "newHead":
					http.HttpContext.Session.Remove("newHead_manufacturer");
					http.HttpContext.Session.Remove("newHead_description");
					http.HttpContext.Session.Remove("newHead_partNo");
					http.HttpContext.Session.Remove("newHead_serialNo");
					for (int i = 1; i <= 12; i++)
					{
						http.HttpContext.Session.Remove("newHead_chamberVol" + i);
					}
					break;
				case "newPiston":
					http.HttpContext.Session.Remove("newPiston_manufacturer");
					http.HttpContext.Session.Remove("newPiston_description");
					http.HttpContext.Session.Remove("newPiston_partNo");
					http.HttpContext.Session.Remove("newPiston_serialNo");
					http.HttpContext.Session.Remove("newPiston_creviceVol");
					http.HttpContext.Session.Remove("newPiston_buttGap");
					http.HttpContext.Session.Remove("newPiston_cylVol");
					http.HttpContext.Session.Remove("newPiston_ringGap");
					http.HttpContext.Session.Remove("newPiston_cylNum");
					break;
				case "newInj":
					http.HttpContext.Session.Remove("newInj_injType");
					http.HttpContext.Session.Remove("newInj_manufacturer");
					http.HttpContext.Session.Remove("newInj_partNo");
					http.HttpContext.Session.Remove("newInj_serialNo");
					http.HttpContext.Session.Remove("newInj_nozzelCnt");
					http.HttpContext.Session.Remove("newInj_qStatRefPress");
					http.HttpContext.Session.Remove("newInj_maxPress");
					break;
				case "newOil":
					http.HttpContext.Session.Remove("newOil_manufacturer");
					http.HttpContext.Session.Remove("newOil_range");
					http.HttpContext.Session.Remove("newOil_grade");
					break;
				case "newCoolant":
					http.HttpContext.Session.Remove("newCoolant_type");
					http.HttpContext.Session.Remove("newCoolant_productCode");
					break;
				default:
                    break;
            }
        }
    }
}