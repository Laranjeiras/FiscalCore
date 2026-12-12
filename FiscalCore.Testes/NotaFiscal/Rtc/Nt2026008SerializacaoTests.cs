using FiscalCore.NotaFiscal.Informacoes.Detalhe;
using FiscalCore.NotaFiscal.Informacoes.Detalhe.Tributacao;
using FiscalCore.NotaFiscal.Informacoes.Detalhe.Tributacao.Estadual;
using FiscalCore.NotaFiscal.Informacoes.Detalhe.Tributacao.Rtc;
using FiscalCore.NotaFiscal.Informacoes.Total;
using FiscalCore.Utils;
using Xunit;

namespace FiscalCore.Testes.NotaFiscal.Rtc;

// NT 2026.008 (PL 010h): ICMSPrevistoPagtoAntecip, vItem, DFeReferenciado, IS/ISTot e vNFTot.
public sealed class Nt2026008SerializacaoTests
{
    private const string ChaveRef = "33260811222333000181550010000000011000000016";

    private static int Pos(string xml, string tag) => xml.IndexOf(tag, System.StringComparison.Ordinal);

    // ICMSPrevistoPagtoAntecip

    [Fact]
    public void ICMS_ComPrevistoPagtoAntecip_SerializaVICMSPrevistoComDuasCasas()
    {
        var icms = new ICMS { TipoICMS = new ICMSPrevistoPagtoAntecip { vICMSPrevisto = 150.5m } };

        var xml = XmlUtils.ClasseParaXmlString(icms);

        Assert.Contains("<ICMSPrevistoPagtoAntecip><vICMSPrevisto>150.50</vICMSPrevisto></ICMSPrevistoPagtoAntecip>", xml);
    }

    [Fact]
    public void Imposto_ComICMSPrevistoPagtoAntecip_SaiEmImpostoICMS()
    {
        var imposto = new imposto
        {
            ICMS = new ICMS { TipoICMS = new ICMSPrevistoPagtoAntecip { vICMSPrevisto = 10m } }
        };

        var xml = XmlUtils.ClasseParaXmlString(imposto);

        Assert.Contains("<ICMS><ICMSPrevistoPagtoAntecip><vICMSPrevisto>10.00</vICMSPrevisto></ICMSPrevistoPagtoAntecip></ICMS>", xml);
    }

    // det: vItem e DFeReferenciado

    [Fact]
    public void Det_SemVItemENemDFeReferenciado_NaoSerializa()
    {
        var xml = XmlUtils.ClasseParaXmlString(new det { nItem = 1 });

        Assert.DoesNotContain("vItem", xml);
        Assert.DoesNotContain("DFeReferenciado", xml);
    }

    [Fact]
    public void Det_ComVItemEDFeReferenciado_SerializaDepoisDeInfAdProdNaOrdemDoXsd()
    {
        var det = new det
        {
            nItem = 1,
            impostoDevol = new impostoDevol { pDevol = 10m, IPI = new IPIDevolvido { vIPIDevol = 1m } },
            infAdProd = "INFO",
            vItem = 99.9m,
            DFeReferenciado = new DFeReferenciado { chaveAcesso = ChaveRef, nItem = 3 }
        };

        var xml = XmlUtils.ClasseParaXmlString(det);

        Assert.Contains("<vItem>99.90</vItem>", xml);
        Assert.Contains($"<DFeReferenciado><chaveAcesso>{ChaveRef}</chaveAcesso><nItem>3</nItem></DFeReferenciado>", xml);
        var impostoDevolPos = Pos(xml, "<impostoDevol>");
        var infAdProd = Pos(xml, "<infAdProd>");
        var vItem = Pos(xml, "<vItem>");
        var dfe = Pos(xml, "<DFeReferenciado>");
        Assert.True(impostoDevolPos < infAdProd && infAdProd < vItem && vItem < dfe, xml);
    }

    [Fact]
    public void DFeReferenciado_SemNItem_OmiteNItem()
    {
        var det = new det { nItem = 1, DFeReferenciado = new DFeReferenciado { chaveAcesso = ChaveRef } };

        var xml = XmlUtils.ClasseParaXmlString(det);

        Assert.Contains($"<DFeReferenciado><chaveAcesso>{ChaveRef}</chaveAcesso></DFeReferenciado>", xml);
    }

    // imposto.IS

    [Fact]
    public void Imposto_SemIS_NaoSerializaIS()
    {
        var xml = XmlUtils.ClasseParaXmlString(new imposto());

        Assert.DoesNotContain("<IS>", xml);
    }

    [Fact]
    public void Imposto_ComISCompleto_SerializaNaOrdemDoXsdEntreICMSUFDestEIBSCBS()
    {
        var imposto = new imposto
        {
            IS = new TIS
            {
                CSTIS = "000",
                cClassTribIS = "000001",
                vBCIS = 100m,
                pIS = 0.25m,
                adRemIS = 1.5m,
                uTrib = "LT",
                qTrib = 2m,
                vIS = 0.25m
            },
            IBSCBS = new IBSCBS { CST = "000", cClassTrib = "000001" }
        };

        var xml = XmlUtils.ClasseParaXmlString(imposto);

        Assert.Contains(
            "<IS><CSTIS>000</CSTIS><cClassTribIS>000001</cClassTribIS><vBCIS>100.00</vBCIS><pIS>0.2500</pIS>" +
            "<adRemIS>1.5000</adRemIS><uTrib>LT</uTrib><qTrib>2.0000</qTrib><vIS>0.25</vIS></IS>",
            xml);
        Assert.True(Pos(xml, "<IS>") < Pos(xml, "<IBSCBS>"), xml);
    }

    [Fact]
    public void Imposto_ComISSoCstEClasse_OmiteOBlocoOpcional()
    {
        var imposto = new imposto { IS = new TIS { CSTIS = "000", cClassTribIS = "000001" } };

        var xml = XmlUtils.ClasseParaXmlString(imposto);

        Assert.Contains("<IS><CSTIS>000</CSTIS><cClassTribIS>000001</cClassTribIS></IS>", xml);
        Assert.DoesNotContain("vBCIS", xml);
        Assert.DoesNotContain("adRemIS", xml);
        Assert.DoesNotContain("uTrib", xml);
        Assert.DoesNotContain("vIS", xml);
    }

    // total.ISTot e total.vNFTot

    [Fact]
    public void Total_SemISTotENemVNFTot_NaoSerializa()
    {
        var xml = XmlUtils.ClasseParaXmlString(new total { ICMSTot = new ICMSTot() });

        Assert.DoesNotContain("ISTot", xml);
        Assert.DoesNotContain("vNFTot", xml);
    }

    [Fact]
    public void Total_ComISTotEVNFTot_SerializaNaOrdemDoXsd()
    {
        var total = new total
        {
            ICMSTot = new ICMSTot(),
            retTrib = new retTrib(),
            ISTot = new ISTot { vIS = 12.3m },
            IBSCBSTot = new IBSCBSTot { vBCIBSCBS = 1m },
            vNFTot = 1234.5m
        };

        var xml = XmlUtils.ClasseParaXmlString(total);

        Assert.Contains("<ISTot><vIS>12.30</vIS></ISTot>", xml);
        Assert.Contains("<vNFTot>1234.50</vNFTot>", xml);
        var icmsTot = Pos(xml, "<ICMSTot>");
        var retTrib = Pos(xml, "<retTrib");
        var isTot = Pos(xml, "<ISTot>");
        var ibscbsTot = Pos(xml, "<IBSCBSTot>");
        var vNFTot = Pos(xml, "<vNFTot>");
        Assert.True(icmsTot < retTrib && retTrib < isTot && isTot < ibscbsTot && ibscbsTot < vNFTot, xml);
    }
}
