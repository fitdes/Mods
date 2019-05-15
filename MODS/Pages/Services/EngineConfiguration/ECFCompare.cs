using MODS.TestEngDbModels;

namespace MODS.Pages.Services.EngineConfiguration
{
	public static class ECFCompare
	{
		public static bool CompareEng(Eng engOld, Eng engNew)
		{
			//project, engine no, description, cylno, engine type, cellno (update only)
			//block geometry - bore, stroke, rod length, crank throw, compression ratio, crank offset, pin offset, capacity (if not null?)
			return true;
		}
		//oil - manufacturer (oil specific), range, grade
		//coolant - type, ratio
		//turbo - number, type, manufacturer, customer pn, serial no, location
		//cam - number, type, pn, sn, mop, location
		//head - number, manufacturer, pn, sn, loc
		//inj - type, number, manufacturer, pn, sn, loc
		//piston - number, manufacturer, pn, sn, loc
	}
}
