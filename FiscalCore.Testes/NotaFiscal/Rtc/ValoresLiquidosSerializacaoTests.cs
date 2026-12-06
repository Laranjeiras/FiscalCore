using FiscalCore.NotaFiscal.Informacoes.Detalhe;
using FiscalCore.NotaFiscal.Informacoes.Total;
using FiscalCore.Utils;
using Xunit;

namespace FiscalCore.Testes.NotaFiscal.Rtc;

// NT 2026.008 v1.01: sequência I11a (vUnComLiq, vProdLiq) logo após vProd e vProdLiqTot abrindo o total.
public sealed class ValoresLiquidosSerializacaoTests
{
    private static prod CriarProd() => new()
    {
        cProd = "1",
        xProd = "TABUA",
        NCM = "44219900",
        CFOP = 5102,
        uCom = "UN",
        qCom = 3m,
        vUnCom = 33.3333333333m,
        vProd = 100m,
        uTrib = "UN",
        qTrib = 3m,
        vUnTrib = 33.3333333333m
    };

    [Fact]
    public void Prod_SemValoresLiquidos_NaoSerializaI11a()
    {
        var xml = XmlUtils.ClasseParaXmlString(CriarProd());

        Assert.DoesNotContain("vUnComLiq", xml);
        Assert.DoesNotContain("vProdLiq", xml);
    }

    [Fact]
    public void Prod_ComValoresLiquidos_SerializaI11aEntreVProdECEANTrib()
    {
        var prod = CriarProd();
        prod.vUnComLiq = 33.33333333333m;
        prod.vProdLiq = 100m;

        var xml = XmlUtils.ClasseParaXmlString(prod);

        Assert.Contains("<vUnComLiq>33.3333333333</vUnComLiq>", xml);
        var vProd = xml.IndexOf("<vProd>", System.StringComparison.Ordinal);
        var vUnComLiq = xml.IndexOf("<vUnComLiq>", System.StringComparison.Ordinal);
        var vProdLiq = xml.IndexOf("<vProdLiq>", System.StringComparison.Ordinal);
        var cEANTrib = xml.IndexOf("<cEANTrib", System.StringComparison.Ordinal);
        Assert.True(vProd < vUnComLiq && vUnComLiq < vProdLiq && vProdLiq < cEANTrib, xml);
    }

    [Fact]
    public void Prod_SoUmDosValoresLiquidos_NaoSerializaASequenciaIncompleta()
    {
        var prod = CriarProd();
        prod.vProdLiq = 100m;

        var xml = XmlUtils.ClasseParaXmlString(prod);

        Assert.DoesNotContain("vProdLiq", xml);
    }

    [Fact]
    public void Total_ComVProdLiqTot_SerializaAntesDoICMSTot()
    {
        var total = new total { vProdLiqTot = 281.8m, ICMSTot = new ICMSTot() };

        var xml = XmlUtils.ClasseParaXmlString(total);

        Assert.Contains("<vProdLiqTot>281.80</vProdLiqTot>", xml);
        Assert.True(xml.IndexOf("<vProdLiqTot>", System.StringComparison.Ordinal) < xml.IndexOf("<ICMSTot>", System.StringComparison.Ordinal), xml);
    }

    [Fact]
    public void Total_SemVProdLiqTot_NaoSerializa()
    {
        var xml = XmlUtils.ClasseParaXmlString(new total { ICMSTot = new ICMSTot() });

        Assert.DoesNotContain("vProdLiqTot", xml);
    }
}
