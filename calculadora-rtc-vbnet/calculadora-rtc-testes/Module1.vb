Imports calculadora_rtc_vbnet
Imports calculadora_rtc_vbnet.gerarxml
Imports Newtonsoft.Json
Imports System.Collections.Generic
Imports System.Xml

Module Module1

    ' Serializador JSON para simular o JSON_PRETTY_PRINT do PHP
    Private ReadOnly jsonSettings As New JsonSerializerSettings With {
        .NullValueHandling = NullValueHandling.Ignore,
        .Formatting = Newtonsoft.Json.Formatting.Indented
    }

    Sub Main()

        Console.WriteLine("Iniciando testes...")

        'TesteAliquotaMunicipio()
        'TesteAliquotaUf()
        'TesteAliquotaUniao()
        'TesteCbsIbs()
        'TesteCbsIbsMercadorias()
        'TesteClassificacoesTributarias()
        'TesteCsCbsIbs()
        'TesteCsImpostoSeletivo()
        'TesteFundamentosLegais()
        'TesteGerarXml()
        'TesteImpostoSeletivo()
        'TesteIsMercadorias()
        'TesteMunicipios()
        'TesteNbs()
        'TesteNcm()
        'TestePedagio()
        'TesteRegimeGeral()
        'TesteUfs()
        'TesteVersao()
        TesteValidarXml()


        Console.WriteLine("Testes finalizados. Pressione Enter para sair.")
        Console.ReadLine()
    End Sub

    Public Sub TesteAliquotaMunicipio()
        Console.WriteLine("--- [ TesteAliquotaMunicipio ] ---")
        Dim ns As New NsCalculadoraRTC()
        ' 4314902 = Porto Alegre (PHP usou int, mas o código da API espera string)
        Dim resultado As String = ns.AliquotaMunicipio("4314902", "2027-01-01")
        Console.WriteLine(resultado)
    End Sub

    Public Sub TesteAliquotaUf()
        Console.WriteLine("--- [ TesteAliquotaUf ] ---")
        Dim ns As New NsCalculadoraRTC()
        ' 43 = Rio Grande do Sul (PHP usou int, mas o código da API espera string)
        Dim resultado As String = ns.AliquotaUf("43", "2027-01-01")
        Console.WriteLine(resultado)
    End Sub

    Public Sub TesteAliquotaUniao()
        Console.WriteLine("--- [ TesteAliquotaUniao ] ---")
        Dim ns As New NsCalculadoraRTC()
        Dim resultado As String = ns.AliquotaUniao("2027-01-01")
        Console.WriteLine(resultado)
    End Sub

    Public Sub TesteCbsIbs()
        Console.WriteLine("--- [ TesteCbsIbs ] ---")
        Dim ns As New NsCalculadoraRTC()
        Dim resultado As String = ns.CbsIbs("2027-01-01")
        Console.WriteLine(resultado)
    End Sub

    Public Sub TesteCbsIbsMercadorias()
        Console.WriteLine("--- [ TesteCbsIbsMercadorias ] ---")
        Dim ns As New NsCalculadoraRTC()
        Dim req As New CbsIbsMercadoriasReq()

        req.valorFornecimento = 105
        req.ajusteValorOperacao = 5
        req.juros = 5
        req.multas = 5
        req.acrescimos = 5
        req.encargos = 5
        req.descontosCondicionais = 5
        req.fretePorDentro = 5
        req.outrosTributos = 5
        req.impostoSeletivo = 5
        req.demaisImportancias = 5
        req.icms = 5
        req.iss = 5
        req.pis = 5
        req.cofins = 5

        Dim conteudo As String = JsonConvert.SerializeObject(req, jsonSettings)
        Dim tpConteudo As String = "json"

        Dim retorno As String = ns.CbsIbsMercadorias(conteudo, tpConteudo)
        Console.WriteLine(retorno)
    End Sub

    Public Sub TesteClassificacoesTributarias()
        Console.WriteLine("--- [ TesteClassificacoesTributarias ] ---")
        Dim ns As New NsCalculadoraRTC()
        Dim idCst As String = "1" ' PHP usou int
        Dim data As String = "2026-01-01"

        Dim resultado As String = ns.ClassificacoesTributarias(idCst, data)
        Console.WriteLine(resultado)
    End Sub

    Public Sub TesteCsCbsIbs()
        Console.WriteLine("--- [ TesteCsCbsIbs ] ---")
        Dim ns As New NsCalculadoraRTC()
        Dim resultado As String = ns.CsCbsIbs("2027-01-01")
        Console.WriteLine(resultado)
    End Sub

    Public Sub TesteCsImpostoSeletivo()
        Console.WriteLine("--- [ TesteCsImpostoSeletivo ] ---")
        Dim ns As New NsCalculadoraRTC()
        Dim resultado As String = ns.CsImpostoSeletivo("2027-01-01")
        Console.WriteLine(resultado)
    End Sub

    Public Sub TesteFundamentosLegais()
        Console.WriteLine("--- [ TesteFundamentosLegais ] ---")
        Dim ns As New NsCalculadoraRTC()
        Dim data As String = "2027-01-01"
        Dim resultado As String = ns.FundamentacoesLegais(data)
        Console.WriteLine(resultado)
    End Sub

    Public Sub TesteGerarXml()
        Console.WriteLine("--- [ TesteGerarXml ] ---")
        Dim NsCalculadoraRTC As New NsCalculadoraRTC()
        Dim req As New GerarXmlReq()
        Dim obj As New GerarXmlObjeto()

        obj.nObj = 0
        obj.tribCalc = New GerarXmlTribCalc()

        obj.tribCalc.IS = New GerarXmlIS()
        obj.tribCalc.IS.CSTIS = 0
        obj.tribCalc.IS.cClassTribIS = "string"
        obj.tribCalc.IS.vBCIS = 0
        obj.tribCalc.IS.pIS = 0
        obj.tribCalc.IS.pISEspec = 0
        obj.tribCalc.IS.uTrib = "string"
        obj.tribCalc.IS.qTrib = 0
        obj.tribCalc.IS.vIS = 0
        obj.tribCalc.IS.memoriaCalculo = "string"

        obj.tribCalc.IBSCBS = New GerarXmlIBSCBS()
        obj.tribCalc.IBSCBS.CST = 0
        obj.tribCalc.IBSCBS.cClassTrib = "string"

        Dim gIBSCBS As New GerarXmlGIBSCBS()
        gIBSCBS.vBC = 0

        gIBSCBS.gIBSUF = New GerarXmlGIBSUF()
        gIBSCBS.gIBSUF.pIBSUF = 0
        gIBSCBS.gIBSUF.gDif = New With {.pDif = 0, .vDif = 0}
        gIBSCBS.gIBSUF.gDevTrib = New With {.vDevTrib = 0}
        gIBSCBS.gIBSUF.gRed = New With {.pRedAliq = 0, .pAliqEfet = 0}
        gIBSCBS.gIBSUF.vIBSUF = 0
        gIBSCBS.gIBSUF.memoriaCalculo = "string"

        gIBSCBS.gIBSMun = New GerarXmlGIBSMun()
        gIBSCBS.gIBSMun.pIBSMun = 0
        gIBSCBS.gIBSMun.gDif = New With {.pDif = 0, .vDif = 0}
        gIBSCBS.gIBSMun.gDevTrib = New With {.vDevTrib = 0}
        gIBSCBS.gIBSMun.gRed = New With {.pRedAliq = 0, .pAliqEfet = 0}
        gIBSCBS.gIBSMun.vIBSMun = 0
        gIBSCBS.gIBSMun.memoriaCalculo = "string"

        gIBSCBS.gCBS = New GerarXmlGCBSItem()
        gIBSCBS.gCBS.pCBS = 0
        gIBSCBS.gCBS.gDif = New With {.pDif = 0, .vDif = 0}
        gIBSCBS.gCBS.gDevTrib = New With {.vDevTrib = 0}
        gIBSCBS.gCBS.gRed = New With {.pRedAliq = 0, .pAliqEfet = 0}
        gIBSCBS.gCBS.vCBS = 0
        gIBSCBS.gCBS.memoriaCalculo = "string"

        gIBSCBS.gTribRegular = New GerarXmlGTribRegular()
        gIBSCBS.gTribRegular.CSTReg = 0
        gIBSCBS.gTribRegular.cClassTribReg = "string"
        gIBSCBS.gTribRegular.pAliqEfetRegIBSUF = 0
        gIBSCBS.gTribRegular.vTribRegIBSUF = 0
        gIBSCBS.gTribRegular.pAliqEfetRegIBSMun = 0
        gIBSCBS.gTribRegular.vTribRegIBSMun = 0
        gIBSCBS.gTribRegular.pAliqEfetRegCBS = 0
        gIBSCBS.gTribRegular.vTribRegCBS = 0

        gIBSCBS.gIBSCredPres = New GerarXmlGIBSCredPres()
        gIBSCBS.gIBSCredPres.cCredPres = 0
        gIBSCBS.gIBSCredPres.pCredPres = 0
        gIBSCBS.gIBSCredPres.vCredPres = 0
        gIBSCBS.gIBSCredPres.vCredPresCondSus = 0

        gIBSCBS.gCBSCredPres = New GerarXmlGCBSCredPres()
        gIBSCBS.gCBSCredPres.cCredPres = 0
        gIBSCBS.gCBSCredPres.pCredPres = 0
        gIBSCBS.gCBSCredPres.vCredPres = 0
        gIBSCBS.gCBSCredPres.vCredPresCondSus = 0

        gIBSCBS.gTribCompraGov = New GerarXmlGTribCompraGov()
        gIBSCBS.gTribCompraGov.pAliqIBSUF = 0
        gIBSCBS.gTribCompraGov.vTribIBSUF = 0
        gIBSCBS.gTribCompraGov.pAliqIBSMun = 0
        gIBSCBS.gTribCompraGov.vTribIBSMun = 0
        gIBSCBS.gTribCompraGov.pAliqCBS = 0
        gIBSCBS.gTribCompraGov.vTribCBS = 0

        obj.tribCalc.IBSCBS.gIBSCBS = gIBSCBS

        obj.tribCalc.IBSCBS.gIBSCBSMono = New GerarXmlGIBSCBSMono()
        obj.tribCalc.IBSCBS.gIBSCBSMono.qBCMono = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.adRemIBS = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.adRemCBS = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.vIBSMono = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.vCBSMono = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.qBCMonoReten = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.adRemIBSReten = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.vIBSMonoReten = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.adRemCBSReten = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.vCBSMonoReten = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.qBCMonoRet = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.adRemIBSRet = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.vIBSMonoRet = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.adRemCBSRet = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.vCBSMonoRet = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.pDifIBS = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.vIBSMonoDif = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.pDifCBS = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.vCBSMonoDif = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.vTotIBSMonoItem = 0
        obj.tribCalc.IBSCBS.gIBSCBSMono.vTotCBSMonoItem = 0

        obj.tribCalc.IBSCBS.gTransfCred = New GerarXmlGTransfCred()
        obj.tribCalc.IBSCBS.gTransfCred.vIBS = 0
        obj.tribCalc.IBSCBS.gTransfCred.vCBS = 0

        obj.tribCalc.IBSCBS.gCredPresIBSZFM = New GerarXmlGCredPresIBSZFM()
        obj.tribCalc.IBSCBS.gCredPresIBSZFM.tpCredPresIBSZFM = 0
        obj.tribCalc.IBSCBS.gCredPresIBSZFM.vCredPresIBSZFM = 0

        req.objetos = New List(Of GerarXmlObjeto)()
        req.objetos.Add(obj)

        req.total = New GerarXmlTotal()
        req.total.tribCalc = New GerarXmlTotalTribCalc()

        req.total.tribCalc.ISTot = New GerarXmlISTot()
        req.total.tribCalc.ISTot.vIS = 0

        req.total.tribCalc.IBSCBSTot = New GerarXmlIBSCBSTot()
        req.total.tribCalc.IBSCBSTot.vBCIBSCBS = 0

        req.total.tribCalc.IBSCBSTot.gIBS = New GerarXmlGIBSTot()
        req.total.tribCalc.IBSCBSTot.gIBS.gIBSUF = New GerarXmlGIBSUFTot()
        req.total.tribCalc.IBSCBSTot.gIBS.gIBSUF.vDif = 0
        req.total.tribCalc.IBSCBSTot.gIBS.gIBSUF.vDevTrib = 0
        req.total.tribCalc.IBSCBSTot.gIBS.gIBSUF.vIBSUF = 0

        req.total.tribCalc.IBSCBSTot.gIBS.gIBSMun = New GerarXmlGIBSMunTot()
        req.total.tribCalc.IBSCBSTot.gIBS.gIBSMun.vDif = 0
        req.total.tribCalc.IBSCBSTot.gIBS.gIBSMun.vDevTrib = 0
        req.total.tribCalc.IBSCBSTot.gIBS.gIBSMun.vIBSMun = 0

        req.total.tribCalc.IBSCBSTot.gIBS.vIBS = 0
        req.total.tribCalc.IBSCBSTot.gIBS.vCredPres = 0
        req.total.tribCalc.IBSCBSTot.gIBS.vCredPresCondSus = 0

        req.total.tribCalc.IBSCBSTot.gCBS = New GerarXmlGCBSSubTot()
        req.total.tribCalc.IBSCBSTot.gCBS.vDif = 0
        req.total.tribCalc.IBSCBSTot.gCBS.vDevTrib = 0
        req.total.tribCalc.IBSCBSTot.gCBS.vCBS = 0
        req.total.tribCalc.IBSCBSTot.gCBS.vCredPres = 0
        req.total.tribCalc.IBSCBSTot.gCBS.vCredPresCondSus = 0

        req.total.tribCalc.IBSCBSTot.gMono = New GerarXmlGMono()
        req.total.tribCalc.IBSCBSTot.gMono.vIBSMono = 0
        req.total.tribCalc.IBSCBSTot.gMono.vCBSMono = 0
        req.total.tribCalc.IBSCBSTot.gMono.vIBSMonoReten = 0
        req.total.tribCalc.IBSCBSTot.gMono.vCBSMonoReten = 0
        req.total.tribCalc.IBSCBSTot.gMono.vIBSMonoRet = 0
        req.total.tribCalc.IBSCBSTot.gMono.vCBSMonoRet = 0

        Dim json As String = JsonConvert.SerializeObject(req, jsonSettings)

        Dim retorno = NsCalculadoraRTC.GerarXml(json, "json")
        Console.WriteLine(retorno)
    End Sub

    Public Sub TesteImpostoSeletivo()
        Console.WriteLine("--- [ TesteImpostoSeletivo ] ---")
        Dim ns As New NsCalculadoraRTC()
        Dim resultado As String = ns.ImpostoSeletivo("2027-01-01")
        Console.WriteLine(resultado)
    End Sub

    Public Sub TesteVersao()
        Console.WriteLine("--- [ TesteVersao ] ---")
        Dim ns As New NsCalculadoraRTC()
        Dim resposta As String = ns.Versao()
        Console.WriteLine(resposta)
    End Sub

    Public Sub TestePedagio()
        Console.WriteLine("--- [ TestePedagio ] ---")
        Dim NsCalculadoraRTC As New NsCalculadoraRTC()

        Dim req As New PedagioReq()
        req.dataHoraEmissao = "2027-01-01T09:50:05-03:00"
        req.codigoMunicipioOrigem = 4314902
        req.ufMunicipioOrigem = "RS"
        req.cst = "000"
        req.baseCalculo = 200
        req.cClassTrib = "string" ' Em VB.NET, isso será sobrescrito pela linha abaixo
        req.cClassTrib = "000002"

        Dim trecho As New PedagioTrecho()
        trecho.numero = 1
        trecho.municipio = 4314902
        trecho.uf = "RS"
        trecho.extensao = 10

        req.trechos = New List(Of PedagioTrecho)()
        req.trechos.Add(trecho)

        Dim json As String = JsonConvert.SerializeObject(req, jsonSettings)
        Dim retorno As String = NsCalculadoraRTC.Pedagio(json, "json")

        Console.WriteLine(retorno)
    End Sub

    Public Sub TesteUfs()
        Console.WriteLine("--- [ TesteUfs ] ---")
        Dim ns As New NsCalculadoraRTC()
        Dim resultado As String = ns.Ufs()
        Console.WriteLine(resultado)
    End Sub

    Public Sub TesteIsMercadorias()
        Console.WriteLine("--- [ TesteIsMercadorias ] ---")
        Dim NsCalculadoraRTC As New NsCalculadoraRTC()
        Dim req As New IsMercadoriasReq()

        req.valorIntegralCobrado = 105
        req.ajusteValorOperacao = 5
        req.juros = 5
        req.multas = 5
        req.acrescimos = 5
        req.encargos = 5
        req.descontosCondicionais = 5
        req.fretePorDentro = 5
        req.outrosTributos = 5
        req.demaisImportancias = 5
        req.icms = 5
        req.iss = 5
        req.pis = 5
        req.cofins = 5
        req.bonificacao = 5
        req.devolucaoVendas = 5

        Dim conteudo As String = JsonConvert.SerializeObject(req, jsonSettings)
        Dim tpConteudo As String = "json"

        Dim retorno As String = NsCalculadoraRTC.IsMercadorias(conteudo, tpConteudo)
        Console.WriteLine(retorno)
    End Sub

    Public Sub TesteMunicipios()
        Console.WriteLine("--- [ TesteMunicipios ] ---")
        Dim ns As New NsCalculadoraRTC()
        Dim resultado As String = ns.MunicipiosPorUf("RS")
        Console.WriteLine(resultado)
    End Sub

    Public Sub TesteValidarXml()
        Console.WriteLine("--- [ TesteValidarXml ] ---")
        Dim NsCalculadoraRTC As New NsCalculadoraRTC()

        ' Usamos Literais XML (XML Literals) do VB.NET, que já é importado (System.Xml)
        Dim xml As String = <infNFe>
                                <det nItem="1">
                                    <imposto>
                                        <IBSCBS>
                                            <CST>000</CST>
                                            <cClassTrib>000001</cClassTrib>
                                            <gIBSCBS>
                                                <vBC>200.00</vBC>
                                                <gIBSUF>
                                                    <pIBSUF>0.10</pIBSUF>
                                                    <vIBSUF>0.20</vIBSUF>
                                                </gIBSUF>
                                                <gIBSMun>
                                                    <pIBSMun>0.00</pIBSMun>
                                                    <vIBSMun>0.00</vIBSMun>
                                                </gIBSMun>
                                                <gCBS>
                                                    <pCBS>0.90</pCBS>
                                                    <vCBS>1.80</vCBS>
                                                </gCBS>
                                            </gIBSCBS>
                                        </IBSCBS>
                                    </imposto>
                                </det>
                                <total>
                                    <IBSCBSTot>
                                        <vBCIBSCBS>200.00</vBCIBSCBS>
                                        <gIBS>
                                            <gIBSUF>
                                                <vDif>0.00</vDif>
                                                <vDevTrib>0.00</vDevTrib>
                                                <vIBSUF>0.20</vIBSUF>
                                            </gIBSUF>
                                            <gIBSMun>
                                                <vDif>0.00</vDif>
                                                <vDevTrib>0.00</vDevTrib>
                                                <vIBSMun>0.00</vIBSMun>
                                            </gIBSMun>
                                            <vIBS>0.20</vIBS>
                                            <vCredPres>0.00</vCredPres>
                                            <vCredPresCondSus>0.00</vCredPresCondSus>
                                        </gIBS>
                                        <gCBS>
                                            <vDif>0.00</vDif>
                                            <vDevTrib>0.00</vDevTrib>
                                            <vCBS>1.80</vCBS>
                                            <vCredPres>0.00</vCredPres>
                                            <vCredPresCondSus>0.00</vCredPresCondSus>
                                        </gCBS>
                                    </IBSCBSTot>
                                </total>
                            </infNFe>.ToString()

        Dim retorno As String = NsCalculadoraRTC.ValidarXml(xml, "xml")
        Console.WriteLine(retorno)
    End Sub

    Public Sub TesteRegimeGeral()
        Console.WriteLine("--- [ TesteRegimeGeral ] ---")
        Dim NsCalculadoraRTC As New NsCalculadoraRTC()

        Dim req As New RegimeGeralReq()
        req.id = "6194602ea71cbf9431c236de4409d920"
        req.versao = "0.0.1"
        req.dataHoraEmissao = "2026-01-01T09:50:05-03:00"
        req.municipio = 4314902
        req.uf = "RS"

        Dim item As New RegimeGeralItem()
        item.numero = 1
        item.ncm = "24021000"
        item.cst = "000"
        item.baseCalculo = 200
        item.quantidade = 1
        item.unidade = "LT"

        item.impostoSeletivo = New RegimeGeralItemImpostoSeletivo()
        item.impostoSeletivo.cst = "000"
        item.impostoSeletivo.baseCalculo = 200
        item.impostoSeletivo.quantidade = 1
        item.impostoSeletivo.unidade = "LT"
        item.impostoSeletivo.impostoInformado = 12
        item.impostoSeletivo.cClassTrib = "000000"

        item.tributacaoRegular = New RegimeGeralItemTributacaoRegular()
        item.tributacaoRegular.cst = "000"
        item.tributacaoRegular.cClassTrib = "000000"

        item.cClassTrib = "000001"

        req.itens = New List(Of RegimeGeralItem)()
        req.itens.Add(item)

        Dim conteudo As String = JsonConvert.SerializeObject(req, jsonSettings)

        Dim retorno As String = NsCalculadoraRTC.RegimeGeral(conteudo, "json")
        Console.WriteLine(retorno)
    End Sub

    Public Sub TesteNbs()
        Console.WriteLine("--- [ TesteNbs ] ---")
        Dim ns As New NsCalculadoraRTC()
        Dim nbs As String = "114052200"
        Dim data As String = "2027-01-01"
        Dim resultado As String = ns.Nbs(nbs, data)
        Console.WriteLine(resultado)
    End Sub

    Public Sub TesteNcm()
        Console.WriteLine("--- [ TesteNcm ] ---")
        Dim ns As New NsCalculadoraRTC()
        Dim resultado As String = ns.Ncm("24021000", "2027-01-01")
        Console.WriteLine(resultado)
    End Sub

End Module