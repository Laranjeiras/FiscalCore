#nullable disable
#pragma warning disable CS8981

#region

using FiscalCore.NotaFiscal.Informacoes.Detalhe.Tributacao;
using FiscalCore.Utils;
using System.Xml.Serialization;

#endregion

namespace FiscalCore.NotaFiscal.Informacoes.Detalhe
{
    public class det
    {
        #region Propriedades

        /// <summary>
        ///     H02 - Número do item do NF
        /// </summary>
        [XmlAttribute]
        public int nItem { get; set; }

        /// <summary>
        ///     I01 - Detalhamento de Produtos e Serviços
        /// </summary>
        public prod prod { get; set; }

        /// <summary>
        ///     M01 - Tributos incidentes no Produto ou Serviço
        /// </summary>
        public imposto imposto { get; set; }

        /// <summary>
        ///     UA01 - Informação do Imposto devolvido
        /// </summary>
        public impostoDevol impostoDevol { get; set; }

        /// <summary>
        ///     V01 - Informações Adicionais do Produto
        /// </summary>
        public string infAdProd { get; set; }

        /// <summary>
        ///     V01a - Valor total do item, correspondente à sua participação no total da nota
        ///     (NT 2026.008). Nulo = omitido.
        /// </summary>
        public decimal? vItem
        {
            get { return _vItem; }
            set { _vItem = value.Arredondar(2); }
        }

        /// <summary>
        ///     V01b - Referenciamento de item de outro DFe (NT 2026.008). Nulo = omitido.
        /// </summary>
        public DFeReferenciado DFeReferenciado { get; set; }

        #endregion

        #region Variaveis Globais

        private decimal? _vItem;

        #endregion

        public bool ShouldSerializevItem()
        {
            return vItem.HasValue;
        }
    }

    /// <summary>
    ///     Referenciamento de item de outros DFe (NT 2026.008, PL 010h).
    /// </summary>
    public class DFeReferenciado
    {
        /// <summary>
        ///     Chave de acesso do DFe referenciado
        /// </summary>
        public string chaveAcesso { get; set; }

        /// <summary>
        ///     Número do item do documento referenciado (atributo nItem do det original). Nulo = omitido.
        /// </summary>
        public int? nItem { get; set; }

        public bool ShouldSerializenItem()
        {
            return nItem.HasValue;
        }
    }
}