using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace MODS.Tools
{
    public class ListClassProperties
    {
        public static List<string> PropertiesFromType(object atype)
        {
            if (atype == null) return new List<string> { };
            Type t = atype.GetType();
            PropertyInfo[] props = t.GetProperties();
            List<string> propNames = new List<string>();
            foreach (PropertyInfo prp in props)
            {
                propNames.Add(prp.Name);
            }
            return propNames;
        }
    }
}
