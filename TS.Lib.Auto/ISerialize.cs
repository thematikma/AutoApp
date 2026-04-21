using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TS.AutoLib
{
    public interface ISerialize
    {
        void Serialize(Autoliste aList, string path);
        Autoliste Deserialize(string path);
    }
}
