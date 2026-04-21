using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TS.AutoLib
{
    [Serializable()]
    public class Autoliste : List<Auto> 
    {
        // Link zur Serialierungsschnittstelle herstellen
        private ISerialize link = null;

        public void Serialize(Autoliste aList, string path)
        {
            link.Serialize(aList, path);
        }

        public Autoliste Deserialize(string path)
        {
            return (Autoliste)link.Deserialize(path);
        }

        public void Connect(ISerialize con)
        {
            this.link = con;
        }
    }
}
