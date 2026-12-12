#nullable disable
#pragma warning disable CS8981
using FiscalCore.Utils;

namespace FiscalCore.NotaFiscal.Informacoes.Total
{
    /// <summary>
    ///     W33a - Totais do Imposto Seletivo (TISTot, PL 010h).
    /// </summary>
    public class ISTot
    {
        /// <summary>
        ///     Valor total do Imposto Seletivo
        /// </summary>
        public decimal vIS
        {
            get { return _vIS; }
            set { _vIS = value.Arredondar(2); }
        }

        private decimal _vIS;
    }
}
