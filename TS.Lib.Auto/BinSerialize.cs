using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TS.AutoLib
{
    [Serializable()]
    public class BinSerialize : ISerialize
    {
        public Autoliste Deserialize(string path)
        {
            FileStream stream = null;
            try
            {

                stream = new FileStream(path, FileMode.Open);
                BinaryFormatter formatter = new BinaryFormatter();
                return (Autoliste)formatter.Deserialize(stream);
            }

            finally
            {
                if (stream != null)
                {
                    stream.Close();
                }
            }
        }

        public void Serialize(Autoliste aList, string path)
        {
            FileStream stream;
            stream = new FileStream(path, FileMode.Create);
            BinaryFormatter formatter = new BinaryFormatter();
            formatter.Serialize(stream, aList);
            stream.Close();
        }
        
    }
}
