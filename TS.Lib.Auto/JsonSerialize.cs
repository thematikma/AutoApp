using System;
using System.IO;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TS.AutoLib
{
    [Serializable()]
    public class JsonSerialize : ISerialize
    {
        public Autoliste Deserialize(string path)
        {
            string jString = File.ReadAllText(path);
            JavaScriptSerializer jSeri = new JavaScriptSerializer();

            var jList = jSeri.Deserialize<List<Auto>>(jString);
            Autoliste aList = new Autoliste();
            aList.AddRange(jList);
            return aList;
        }

        public void Serialize(Autoliste aList, string path)
        {
            JavaScriptSerializer jSeri = new JavaScriptSerializer();
            string jString = jSeri.Serialize(aList);
            File.WriteAllText(path, jString);
        }
    }
}
