#nullable disable
#pragma warning disable CS8981
using FiscalCore.Utils;

namespace FiscalCore.NotaFiscal.Informacoes.Detalhe.Tributacao.Rtc
{
    /// <summary>
    ///     Grupo de informações do Imposto Seletivo do item (TIS, PL 010h).
    ///     O bloco vBCIS, pIS, adRemIS, uTrib, qTrib e vIS é opcional no leiaute: informe vBCIS, pIS e vIS
    ///     juntos (adRemIS e o par uTrib/qTrib são opcionais dentro dele).
    /// </summary>
    public class TIS
    {
        /// <summary>
        ///     Código Situação Tributária do Imposto Seletivo (3 dígitos)
        /// </summary>
        public string CSTIS { get; set; }

        /// <summary>
        ///     Código de Classificação Tributária do Imposto Seletivo (6 dígitos)
        /// </summary>
        public string cClassTribIS { get; set; }

        /// <summary>
        ///     Valor da base de cálculo do IS
        /// </summary>
        public decimal? vBCIS
        {
            get { return _vBCIS; }
            set { _vBCIS = value.Arredondar(2); }
        }

        /// <summary>
        ///     Alíquota do Imposto Seletivo (percentual)
        /// </summary>
        public decimal? pIS
        {
            get { return _pIS; }
            set { _pIS = value.Arredondar(4); }
        }

        /// <summary>
        ///     Alíquota do Imposto Seletivo (por valor)
        /// </summary>
        public decimal? adRemIS
        {
            get { return _adRemIS; }
            set { _adRemIS = value.Arredondar(4); }
        }

        /// <summary>
        ///     Unidade de medida apropriada especificada em lei ordinária para apuração do IS
        /// </summary>
        public string uTrib { get; set; }

        /// <summary>
        ///     Quantidade com base no campo uTrib informado
        /// </summary>
        public decimal? qTrib
        {
            get { return _qTrib; }
            set { _qTrib = value.Arredondar(4); }
        }

        /// <summary>
        ///     Valor do Imposto Seletivo calculado
        /// </summary>
        public decimal? vIS
        {
            get { return _vIS; }
            set { _vIS = value.Arredondar(2); }
        }

        private decimal? _vBCIS;
        private decimal? _pIS;
        private decimal? _adRemIS;
        private decimal? _qTrib;
        private decimal? _vIS;

        public bool ShouldSerializevBCIS() => vBCIS.HasValue;

        public bool ShouldSerializepIS() => pIS.HasValue;

        public bool ShouldSerializeadRemIS() => adRemIS.HasValue;

        public bool ShouldSerializeuTrib() => !string.IsNullOrEmpty(uTrib);

        public bool ShouldSerializeqTrib() => qTrib.HasValue;

        public bool ShouldSerializevIS() => vIS.HasValue;
    }
}
