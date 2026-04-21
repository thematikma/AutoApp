using System;
using System.IO;
using System.Xml.Serialization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TS.AutoLib
{
    [Serializable()]
    public class XmlSerialize : ISerialize
    {
        public Autoliste Deserialize(string path)
        {
            XmlSerializer xSeri = new XmlSerializer(typeof(Autoliste));

            using (FileStream stream = new FileStream(path, FileMode.Open))
            {
                return (Autoliste)xSeri.Deserialize(stream);
            }
        }

        public void Serialize(Autoliste aList, string path)
        {
            XmlSerializer xSeri = new XmlSerializer(typeof(Autoliste));

            using (FileStream stream = new FileStream(path, FileMode.Create))
            {
                xSeri.Serialize(stream, aList);
            }
        }
    }
}
