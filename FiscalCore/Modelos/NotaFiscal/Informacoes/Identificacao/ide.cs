#nullable disable
#pragma warning disable CS8981
using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using FiscalCore.Tipos;
using FiscalCore.Extensions;

namespace FiscalCore.NotaFiscal.Informacoes.Identificacao
{
    public class ide
    {
        #region Propriedades

        /// <summary>
        ///     B02 - Código da UF do emitente do Documento Fiscal. Utilizar a Tabela do IBGE.
        /// </summary>
        public eUF cUF { get; set; }

        /// <summary>
        ///     B03 - Código numérico que compõe a Chave de Acesso. Número aleatório gerado pelo emitente para cada NF-e.
        /// </summary>
        public string cNF { get; set; }

        /// <summary>
        ///     B04 - Descrição da Natureza da Operação
        /// </summary>
        public string natOp { get; set; }


        /// <summary>
        ///     B06 - Modelo do Documento Fiscal
        /// </summary>
        public eModeloDocumento mod { get; set; }

        /// <summary>
        ///     B07 - Série do Documento Fiscal
        ///     <para>série normal 0-889</para>
        ///     <para>Avulsa Fisco 890-899</para>
        ///     <para>SCAN 900-999</para>
        /// </summary>
        public int serie { get; set; }

        /// <summary>
        ///     B08 - Número do Documento Fiscal
        /// </summary>
        public long nNF { get; set; }

        /// <summary>
        ///     B09 - Data de emissão do Documento Fiscal - V2.00
        /// </summary>
        [XmlIgnore]
        public DateTime dEmi { get; set; } //V2.00

        /// <summary>
        ///     Proxy para dEmi no formato AAAA-MM-DD
        /// </summary>
        [XmlElement(ElementName = "dEmi")]
        public string ProxydEmi
        {
            get { return dEmi.ParaDataString(); }
            set { dEmi = DateTime.Parse(value); }
        }

        /// <summary>
        ///     B10 - Data de Saída ou da Entrada da Mercadoria/Produto - V2.00
        /// </summary>
        [XmlIgnore]
        public DateTime dSaiEnt { get; set; } //V2.00

        /// <summary>
        ///     Proxy para dSaiEnt no formato AAAA-MM-DD
        /// </summary>
        [XmlElement(ElementName = "dSaiEnt")]
        public string ProxydSaiEnt
        {
            get { return dSaiEnt.ParaDataString(); }
            set { dSaiEnt = DateTime.Parse(value); }
        }

        /// <summary>
        ///     B09 - Data e Hora de emissão do Documento Fiscal
        /// </summary>
        [XmlIgnore]
        public DateTimeOffset dhEmi { get; set; }

        /// <summary>
        ///     Proxy para dhEmi no formato AAAA-MM-DDThh:mm:ssTZD (UTC - Universal Coordinated Time)
        /// </summary>
        [XmlElement(ElementName = "dhEmi")]
        public string ProxyDhEmi
        {
            get { return dhEmi.ParaDataHoraStringUtc(); }
            set { dhEmi = DateTimeOffset.Parse(value); }
        }

        /// <summary>
        ///     B10 - Data e Hora da saída ou de entrada da mercadoria / produto
        /// </summary>
        [XmlIgnore]
        public DateTimeOffset? dhSaiEnt { get; set; }

        /// <summary>
        ///     Proxy para dhSaiEnt no formato AAAA-MM-DDThh:mm:ssTZD (UTC - Universal Coordinated Time)
        /// </summary>
        [XmlElement(ElementName = "dhSaiEnt")]
        public string ProxydhSaiEnt
        {
            get { return dhSaiEnt.ParaDataHoraStringUtc(); }
            set { dhSaiEnt = DateTimeOffset.Parse(value); }
        }

        /// <summary>
        ///     B11 - Tipo do Documento Fiscal
        /// </summary>
        public eTipoNF tpNF { get; set; }

        /// <summary>
        ///     B11a - Identificador de Local de destino da operação
        /// </summary>
        public eDestinoOperacao? idDest { get; set; } //Nulable por conta da v2.00

        /// <summary>
        ///     B12 - Código do Município de Ocorrência do Fato Gerador (utilizar a tabela do IBGE)
        /// </summary>
        public long cMunFG { get; set; }

        /// <summary>
        ///     B21 - Formato de impressão do DANFE
        /// </summary>
        public eTipoImpressao tpImp { get; set; }

        /// <summary>
        ///     B22 - Tipo de Emissão da NF-e
        /// </summary>
        public eTipoEmissao tpEmis { get; set; }

        /// <summary>
        ///     B23 - Digito Verificador da Chave de Acesso da NF-e
        /// </summary>
        public int cDV { get; set; }

        /// <summary>
        ///     B24 - Identificação do Ambiente
        /// </summary>
        public eTipoAmbiente tpAmb { get; set; }

        /// <summary>
        ///     B25a - Finalidade da emissão da NF-e
        /// </summary>
        public eFinalidade finNFe { get; set; }

        /// <summary>
        ///     B25.1 - Tipo de Nota de Débito
        /// </summary>
        public eTipoNotaDebito? tpNFDebito { get; set; }

        /// <summary>
        ///     B25.2 - Tipo de Nota de Crédito
        /// </summary>
        public eTipoNotaCredito? tpNFCredito { get; set; }

        /// <summary>
        ///     NB01 - Informações de ICMS Previsto.
        ///     Obsoleto: o PL 010h moveu o grupo para o item (det/imposto/ICMS/ICMSPrevistoPagtoAntecip).
        ///     Nunca é serializado.
        /// </summary>
        [System.Obsolete("Use ICMS.TipoICMS = ICMSPrevistoPagtoAntecip (NT 2026.008)")]
        [XmlIgnore]
        public NB01 NB01 { get; set; }

        /// <summary>
        ///     B25a - Indica operação com consumidor final
        /// </summary>
        public eConsumidorFinal? indFinal { get; set; } //Nulable por conta da v2.00

        /// <summary>
        ///     B25b - Indicador de presença do comprador no estabelecimento comercial no momento da operação
        /// </summary>
        public ePresencaComprador? indPres { get; set; } //Nulable por conta da v2.00

        /// <summary>
        ///     B26 - Processo de emissão utilizado com a seguinte codificação:
        /// </summary>
        public eProcessoEmissao procEmi { get; set; }

        /// <summary>
        ///     B27 - versão do aplicativo utilizado no processo de emissão
        /// </summary>
        public string verProc { get; set; }

        /// <summary>
        ///     B28 - Informar apenas para tpEmis diferente de 1
        ///     <para>
        ///         Informar a data e hora de entrada em contingência
        ///     </para>
        /// </summary>
        [XmlIgnore]
        public DateTimeOffset dhCont { get; set; }

        /// <summary>
        ///     Proxy para dhCont no formato AAAA-MM-DDThh:mm:ssTZD (UTC - Universal Coordinated Time)
        /// </summary>
        [XmlElement(ElementName = "dhCont")]
        public string ProxydhCont
        {
            get { return dhCont.ParaDataHoraStringUtc(); }
            set { dhCont = DateTimeOffset.Parse(value); }
        }

        /// <summary>
        ///     B29 - Informar a Justificativa da entrada
        /// </summary>
        public string xJust { get; set; }

        /// <summary>
        ///     BA01 - Informação de Documentos Fiscais referenciados
        /// </summary>
        [XmlElement("NFref")]
        public List<NFref> NFref { get; set; }

        #endregion

        public bool ShouldSerializeidDest()
        {
            return idDest.HasValue;
        }

        public bool ShouldSerializeindFinal()
        {
            return indFinal.HasValue;
        }

        public bool ShouldSerializeindPres()
        {
            return indPres.HasValue;
        }

        public bool ShouldSerializetpNFDebito()
        {
            return tpNFDebito.HasValue;
        }

        public bool ShouldSerializetpNFCredito()
        {
            return tpNFCredito.HasValue;
        }
    }
}