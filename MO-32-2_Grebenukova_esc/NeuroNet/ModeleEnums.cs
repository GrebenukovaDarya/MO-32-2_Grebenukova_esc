using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MO_32_2_Grebenukova_esc.NeuroNet
{
    enum MemoryMode
    {
        GET, 
        SET,
        INIT
    }

    enum NeuronType
    {
        Hidden,
        Output
    }
    enum NetworkMode
    {
        Train,
        Test,
        Demo
    }
}
