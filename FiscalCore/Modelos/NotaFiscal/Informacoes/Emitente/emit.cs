#nullable disable
#pragma warning disable CS8981
using FiscalCore.Extensions;
using FiscalCore.Tipos;
using System;
using System.Text.RegularExpressions;

namespace FiscalCore.NotaFiscal.Informacoes.Emitente
{
    public class emit
    {
        #region Propriedades

        /// <summary>
        ///     C02 - CNPJ do emitente
        /// </summary>
        public string CNPJ
        {
            get { return _cnpj; }
            set
            {
                if (string.IsNullOrEmpty(value)) return;
                if (string.IsNullOrEmpty(_cpf))
                    _cnpj = Regex.Match(value, @"\d+").Value;
                else
                {
                    throw new ArgumentException(ErroCpfCnpjPreenchidos);
                }
            }
        }

        /// <summary>
        ///     C02a - CPF do remetente
        /// </summary>
        public string CPF
        {
            get { return _cpf; }
            set
            {
                if (string.IsNullOrEmpty(value)) return;
                if (string.IsNullOrEmpty(_cnpj))
                    _cpf = Regex.Match(value, @"\d+").Value;
                else
                {
                    throw new ArgumentException(ErroCpfCnpjPreenchidos);
                }
            }
        }

        /// <summary>
        ///     C03 - Razão Social ou Nome do emitente
        /// </summary>
        public string xNome { get; set; }

        /// <summary>
        ///     C04 - Nome fantasia
        /// </summary>
        public string xFant { get; set; }

        /// <summary>
        ///     C05 - Grupo do Endereço do emitente
        /// </summary>
        public enderEmit enderEmit { get; set; }

        /// <summary>
        ///     C17 - Inscrição Estadual
        ///     <para>Campo de informação obrigatória nos casos de emissão própria (procEmi = 0, 2 ou 3).</para>
        ///     <para>
        ///         A IE deve ser informada apenas com algarismos para destinatários contribuintes do ICMS, sem caracteres de
        ///         formatação (ponto, barra, hífen, etc.);
        ///     </para>
        ///     <para>
        ///         O literal “ISENTO” deve ser informado apenas para contribuintes do ICMS que são isentos de inscrição no
        ///         cadastro de contribuintes do ICMS e estejam emitindo NF-e avulsa;
        ///     </para>
        /// </summary>
        public string IE { 
            get { return _ie; }
            set { _ie = value == null ? null : value.SomenteNumeros(); }
        }
        private string _ie;

        /// <summary>
        ///     C18 - IE do Substituto Tributário
        ///     <para>Informar a IE do ST da UF de destino da mercadoria, quando houver a retenção do ICMS ST para a UF de destino.</para>
        /// </summary>
        public string IEST { get; set; }

        /// <summary>
        ///     C19 - Inscrição Municipal
        ///     <para>
        ///         Este campo deve ser informado, quando ocorrer a emissão de NF-e conjugada, com prestação de serviços sujeitos
        ///         ao ISSQN e fornecimento de peças sujeitos ao ICMS.
        ///     </para>
        /// </summary>
        public string IM { get; set; }

        /// <summary>
        ///     C20 - CNAE fiscal
        ///     <para>Este campo deve ser informado quando o campo IM (C19) for informado.</para>
        /// </summary>
        public string CNAE { get; set; }

        /// <summary>
        ///     C21 - Código de Regime Tributário
        /// </summary>
        public eCRT CRT { get; set; }

        /// <summary>
        ///     C21a - Tipo de regime de apuração do IBS e da CBS (NT 2026.005): 1 = Simples Nacional
        ///     com opção pelo regime regular; 2 a 4 = Regime Normal com opção pendente pelo Simples.
        ///     Nulo (omitido) nas demais situações.
        /// </summary>
        public string tpRegimeIBSCBS { get; set; }

        private const string ErroCpfCnpjPreenchidos = "Somente preencher um dos campos: CNPJ ou CPF, para um objeto do tipo emit!";

        #endregion

        #region Variaveis Globais

        private string _cnpj;
        private string _cpf;

        #endregion
    }
}