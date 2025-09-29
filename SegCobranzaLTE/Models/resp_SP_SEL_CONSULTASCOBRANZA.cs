using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SegCobranzaLTE.Models
{
    public class resp_SP_SEL_CONSULTASCOBRANZA
    {
        
                public int nControlID { get; set; }
                public string Poliza { get; set; }
                public string Endoso { get; set; }
                public string Recibo { get; set; }
                public string Contratante { get; set; }
                public string Estatus { get; set; }
                public string Vence { get; set; }
                public string Llamar { get; set; }
                public string Ejecutivo { get; set; }
        

    }
}