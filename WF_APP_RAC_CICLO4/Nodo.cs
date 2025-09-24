using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WF_APP_RAC_CICLO4
{
    internal class Nodo
    {
        private double tmn;
        private Nodo sgnt;
        private Nodo ant;

        public double Tmn { get => tmn; set => tmn = value; }
        internal Nodo Sgnt { get => sgnt; set => sgnt = value; }
        internal Nodo Ant { get => ant; set => ant = value; }
    }
}
