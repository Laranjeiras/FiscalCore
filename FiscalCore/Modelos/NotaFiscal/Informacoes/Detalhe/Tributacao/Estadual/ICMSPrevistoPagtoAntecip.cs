#nullable disable
#pragma warning disable CS8981
using FiscalCore.NotaFiscal.Informacoes.Detalhe.Tributacao.Estadual.Tipos;
using FiscalCore.Utils;

namespace FiscalCore.NotaFiscal.Informacoes.Detalhe.Tributacao.Estadual
{
    /// <summary>
    ///     NB01 - Grupo do ICMS Previsto no Pagamento Antecipado (NT 2026.008, PL 010h).
    ///     Opção do choice <see cref="ICMS.TipoICMS" />; substitui o antigo ide.NB01.
    /// </summary>
    public class ICMSPrevistoPagtoAntecip : ICMSBasico
    {
        #region Propriedades

        /// <summary>
        ///     Valor do ICMS que incidirá no momento do fornecimento futuro
        /// </summary>
        public decimal vICMSPrevisto
        {
            get { return _vICMSPrevisto; }
            set { _vICMSPrevisto = value.Arredondar(2); }
        }

        #endregion

        #region Variaveis Globais

        private decimal _vICMSPrevisto;

        #endregion
    }
}
