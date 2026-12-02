#nullable disable
#pragma warning disable CS8981
using FiscalCore.Utils;

namespace FiscalCore.NotaFiscal.Informacoes.Detalhe.Tributacao.Rtc
{
    /// <summary>
    ///     UB115a - Composição do IBS e da CBS para o Simples Nacional (TTribSN, NT 2026.005).
    ///     gIBSSN é opcional (CRT 2 informa só a CBS); gCBSSN é obrigatório.
    /// </summary>
    public class gTribSN
    {
        /// <summary>
        ///     UB115b - IBS para o Simples Nacional
        /// </summary>
        public gIBSSN gIBSSN { get; set; }

        /// <summary>
        ///     UB115e - CBS para o Simples Nacional
        /// </summary>
        public gCBSSN gCBSSN { get; set; }
    }

    public class gIBSSN
    {
        /// <summary>
        ///     UB115c - Alíquota efetiva do IBS para os optantes do Simples (3v2-4)
        /// </summary>
        public decimal pIBSSN
        {
            get { return _pIBSSN.Arredondar(4); }
            set { _pIBSSN = value.Arredondar(4); }
        }

        /// <summary>
        ///     UB115d - Valor do IBS para os optantes do Simples Nacional
        /// </summary>
        public decimal vIBSSN
        {
            get { return _vIBSSN.Arredondar(2); }
            set { _vIBSSN = value.Arredondar(2); }
        }

        private decimal _pIBSSN;
        private decimal _vIBSSN;
    }

    public class gCBSSN
    {
        /// <summary>
        ///     UB115f - Alíquota efetiva da CBS para os optantes do Simples (3v2-4)
        /// </summary>
        public decimal pCBSSN
        {
            get { return _pCBSSN.Arredondar(4); }
            set { _pCBSSN = value.Arredondar(4); }
        }

        /// <summary>
        ///     UB115g - Valor da CBS para os optantes do Simples Nacional
        /// </summary>
        public decimal vCBSSN
        {
            get { return _vCBSSN.Arredondar(2); }
            set { _vCBSSN = value.Arredondar(2); }
        }

        private decimal _pCBSSN;
        private decimal _vCBSSN;
    }
}
