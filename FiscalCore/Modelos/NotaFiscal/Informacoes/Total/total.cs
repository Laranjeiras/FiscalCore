#nullable disable
#pragma warning disable CS8981



// Autores: 







using FiscalCore.Utils;

namespace FiscalCore.NotaFiscal.Informacoes.Total
{
    public class total
    {
        #region Propriedades

        /// <summary>
        ///     W01a - Valor total líquido dos produtos ou serviços, sem tributos (NT 2026.008). Nulo = omitido.
        /// </summary>
        public decimal? vProdLiqTot
        {
            get { return _vProdLiqTot; }
            set { _vProdLiqTot = value.Arredondar(2); }
        }

        public bool ShouldSerializevProdLiqTot()
        {
            return vProdLiqTot.HasValue;
        }

        private decimal? _vProdLiqTot;

        /// <summary>
        ///     W02 - Grupo Totais referentes ao ICMS
        /// </summary>
        public ICMSTot ICMSTot { get; set; }

        /// <summary>
        ///     W17 - Grupo Totais referentes ao ISSQN
        /// </summary>
        public ISSQNtot ISSQNtot { get; set; }

        /// <summary>
        ///     W23 - Grupo Retenções de Tributos
        /// </summary>
        public retTrib retTrib { get; set; }

        /// <summary>
        ///     W33a - Totais do Imposto Seletivo (NT 2026.008). Entre retTrib e IBSCBSTot. Nulo = omitido no XML.
        /// </summary>
        public ISTot ISTot { get; set; }

        /// <summary>
        ///     W34 - Totais do IBS e da CBS (Reforma Tributária do Consumo). Nulo = omitido no XML.
        /// </summary>
        public IBSCBSTot IBSCBSTot { get; set; }

        /// <summary>
        ///     W60 - Valor total da NF considerando os impostos por fora IBS, CBS e IS (NT 2026.008).
        ///     Último elemento do grupo. Nulo = omitido.
        /// </summary>
        public decimal? vNFTot
        {
            get { return _vNFTot; }
            set { _vNFTot = value.Arredondar(2); }
        }

        private decimal? _vNFTot;

        public bool ShouldSerializevNFTot()
        {
            return vNFTot.HasValue;
        }

        #endregion
    }
}