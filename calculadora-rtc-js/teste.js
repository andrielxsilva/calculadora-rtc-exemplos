const { ApiPilotoCbsService } = require('./index.js');

class Teste {
    constructor() {
        this.api = new ApiPilotoCbsService();
        console.log("Serviço de API instanciado.");
    }

    /**
     * Helper para formatar e exibir a resposta de qualquer teste
     * @param {string} methodName O nome do método sendo testado
     * @param {object} response A resposta (ou erro) vinda do serviço
     */
    handleResponse(methodName, response) {
        console.log(`\n--- [ Resultado: ${methodName} ] ---`);
        if (response.data) {
            console.log("Resposta da API (Sucesso):");
            console.log(JSON.stringify(response.data, null, 2));
        } else if (response.error) {
            console.error("Resposta da API (Erro):");
            console.error(JSON.stringify(response.error, null, 2));
        } else if (response.errors) {
            console.error("Erros Internos da Lib:");
            response.errors.forEach(err => console.error(`- ${err}`));
        } else {
            console.error("Resposta desconhecida:", response);
        }
    }

    async testeAliquotaMunicipio() {
        const response = await this.api.obterAliquotaMunicipio("4314902", "2027-01-01");
        this.handleResponse("testeAliquotaMunicipio", response);
    }

    async testeAliquotaUf() {
        const response = await this.api.obterAliquotaUf("43", "2027-01-01");
        this.handleResponse("testeAliquotaUf", response);
    }

    async testeAliquotaUniao() {
        const response = await this.api.obterAliquotaUniao("2027-01-01");
        this.handleResponse("testeAliquotaUniao", response);
    }

    async testeCbsIbs() {
        const response = await this.api.obterClassificacaoTributariaCIBS("2027-01-01");
        this.handleResponse("testeCbsIbs", response);
    }

    async testeCsCbsIbs() {
        const response = await this.api.obterSituacoesCIBS("2027-01-01");
        this.handleResponse("testeCsCbsIbs", response);
    }

    async testeCsImpostoSeletivo() {
        const response = await this.api.obterSituacoesIS("2027-01-01");
        this.handleResponse("testeCsImpostoSeletivo", response);
    }

    async testeClassificacoesTributarias() {
        const response = await this.api.obterClassificacaoTributaria("1", "2026-01-01");
        this.handleResponse("testeClassificacoesTributarias", response);
    }

    async testeFundamentosLegais() {
        const response = await this.api.obterFundamentacoesLegais("2027-01-01");
        this.handleResponse("testeFundamentosLegais", response);
    }

    async testeImpostoSeletivo() {
        const response = await this.api.obterClassificacaoTributariaIS("2027-01-01");
        this.handleResponse("testeImpostoSeletivo", response);
    }

    async testeMunicipios() {
        const response = await this.api.obterMunicipios("RS");
        this.handleResponse("testeMunicipios", response);
    }

    async testeNbs() {
        const response = await this.api.obterNBS("114052200", "2027-01-01");
        this.handleResponse("testeNbs", response);
    }

    async testeNcm() {
        const response = await this.api.obterNCM("24021000", "2027-01-01");
        this.handleResponse("testeNcm", response);
    }

    async testeUfs() {
        const response = await this.api.obterUfs();
        this.handleResponse("testeUfs", response);
    }

    async testeVersao() {
        const response = await this.api.obterVersao();
        this.handleResponse("testeVersao", response);
    }

    async testeCbsIbsMercadorias() {
        const req = {
            valorFornecimento: 105,
            ajusteValorOperacao: 5,
            juros: 5,
            multas: 5,
            acrescimos: 5,
            encargos: 5,
            descontosCondicionais: 5,
            fretePorDentro: 5,
            outrosTributos: 5,
            impostoSeletivo: 5,
            demaisImportancias: 5,
            icms: 5,
            iss: 5,
            pis: 5,
            cofins: 5
        };
        const response = await this.api.calcularBaseDeCalculoCIBS(req);
        this.handleResponse("testeCbsIbsMercadorias", response);
    }

    async testeIsMercadorias() {
        const req = {
            valorIntegralCobrado: 105,
            ajusteValorOperacao: 5,
            juros: 5,
            multas: 5,
            acrescimos: 5,
            encargos: 5,
            descontosCondicionais: 5,
            fretePorDentro: 5,
            outrosTributos: 5,
            demaisImportancias: 5,
            icms: 5,
            iss: 5,
            pis: 5,
            cofins: 5,
            bonificacao: 5,
            devolucaoVendas: 5
        };
        const response = await this.api.calcularBaseDeCalculoIS(req);
        this.handleResponse("testeIsMercadorias", response);
    }

    async testePedagio() {
        const req = {
            dataHoraEmissao: "2027-01-01T09:50:05-03:00",
            codigoMunicipioOrigem: 4314902,
            ufMunicipioOrigem: "RS",
            cst: "000",
            baseCalculo: 200,
            cClassTrib: "000002",
            trechos: [
                {
                    numero: 1,
                    municipio: 4314902,
                    uf: "RS",
                    extensao: 10
                }
            ]
        };
        const response = await this.api.calcularPedagio(req);
        this.handleResponse("testePedagio", response);
    }

    async testeRegimeGeral() {
        const req = {
            id: "6194602ea71cbf9431c236de4409d920",
            versao: "0.0.1",
            dataHoraEmissao: "2026-01-01T09:50:05-03:00",
            municipio: 4314902,
            uf: "RS",
            itens: [
                {
                    numero: 1,
                    ncm: "24021000",
                    cst: "000",
                    baseCalculo: 200,
                    quantidade: 1,
                    unidade: "LT",
                    impostoSeletivo: {
                        cst: "000",
                        baseCalculo: 200,
                        quantidade: 1,
                        unidade: "LT",
                        impostoInformado: 12,
                        cClassTrib: "000000"
                    },
                    tributacaoRegular: {
                        cst: "000",
                        cClassTrib: "000000"
                    },
                    cClassTrib: "000001"
                }
            ]
        };
        const response = await this.api.calcularRegimeGeral(req);
        this.handleResponse("testeRegimeGeral", response);
    }

    async testeGerarXml() {
        const req = {
            objetos: [
                {
                    nObj: 0,
                    tribCalc: {
                        IS: {
                            CSTIS: 0,
                            cClassTribIS: "string",
                            vBCIS: 0,
                            pIS: 0,
                            pISEspec: 0,
                            uTrib: "string",
                            qTrib: 0,
                            vIS: 0,
                            memoriaCalculo: "string"
                        },
                        IBSCBS: {
                            CST: 0,
                            cClassTrib: "string",
                            gIBSCBS: {
                                vBC: 0,
                                gIBSUF: {
                                    pIBSUF: 0,
                                    gDif: { pDif: 0, vDif: 0 },
                                    gDevTrib: { vDevTrib: 0 },
                                    gRed: { pRedAliq: 0, pAliqEfet: 0 },
                                    vIBSUF: 0,
                                    memoriaCalculo: "string"
                                },
                                gIBSMun: {
                                    pIBSMun: 0,
                                    gDif: { pDif: 0, vDif: 0 },
                                    gDevTrib: { vDevTrib: 0 },
                                    gRed: { pRedAliq: 0, pAliqEfet: 0 },
                                    vIBSMun: 0,
                                    memoriaCalculo: "string"
                                },
                                gCBS: {
                                    pCBS: 0,
                                    gDif: { pDif: 0, vDif: 0 },
                                    gDevTrib: { vDevTrib: 0 },
                                    gRed: { pRedAliq: 0, pAliqEfet: 0 },
                                    vCBS: 0,
                                    memoriaCalculo: "string"
                                },
                                gTribRegular: {
                                    CSTReg: 0,
                                    cClassTribReg: "string",
                                    pAliqEfetRegIBSUF: 0,
                                    vTribRegIBSUF: 0,
                                    pAliqEfetRegIBSMun: 0,
                                    vTribRegIBSMun: 0,
                                    pAliqEfetRegCBS: 0,
                                    vTribRegCBS: 0
                                },
                                gIBSCredPres: {
                                    cCredPres: 0,
                                    pCredPres: 0,
                                    vCredPres: 0,
                                    vCredPresCondSus: 0
                                },
                                gCBSCredPres: {
                                    cCredPres: 0,
                                    pCredPres: 0,
                                    vCredPres: 0,
                                    vCredPresCondSus: 0
                                },
                                gTribCompraGov: {
                                    pAliqIBSUF: 0,
                                    vTribIBSUF: 0,
                                    pAliqIBSMun: 0,
                                    vTribIBSMun: 0,
                                    pAliqCBS: 0,
                                    vTribCBS: 0
                                }
                            },
                            gIBSCBSMono: {
                                qBCMono: 0,
                                adRemIBS: 0,
                                adRemCBS: 0,
                                vIBSMono: 0,
                                vCBSMono: 0,
                                qBCMonoReten: 0,
                                adRemIBSReten: 0,
                                vIBSMonoReten: 0,
                                adRemCBSReten: 0,
                                vCBSMonoReten: 0,
                                qBCMonoRet: 0,
                                adRemIBSRet: 0,
                                vIBSMonoRet: 0,
                                adRemCBSRet: 0,
                                vCBSMonoRet: 0,
                                pDifIBS: 0,
                                vIBSMonoDif: 0,
                                pDifCBS: 0,
                                vCBSMonoDif: 0,
                                vTotIBSMonoItem: 0,
                                vTotCBSMonoItem: 0
                            },
                            gTransfCred: {
                                vIBS: 0,
                                vCBS: 0
                            },
                            gCredPresIBSZFM: {
                                tpCredPresIBSZFM: 0,
                                vCredPresIBSZFM: 0
                            }
                        }
                    }
                }
            ],
            total: {
                tribCalc: {
                    ISTot: {
                        vIS: 0
                    },
                    IBSCBSTot: {
                        vBCIBSCBS: 0,
                        gIBS: {
                            gIBSUF: {
                                vDif: 0,
                                vDevTrib: 0,
                                vIBSUF: 0
                            },
                            gIBSMun: {
                                vDif: 0,
                                vDevTrib: 0,
                                vIBSMun: 0
                            },
                            vIBS: 0,
                            vCredPres: 0,
                            vCredPresCondSus: 0
                        },
                        gCBS: {
                            vDif: 0,
                            vDevTrib: 0,
                            vCBS: 0,
                            vCredPres: 0,
                            vCredPresCondSus: 0
                        },
                        gMono: {
                            vIBSMono: 0,
                            vCBSMono: 0,
                            vIBSMonoReten: 0,
                            vCBSMonoReten: 0,
                            vIBSMonoRet: 0,
                            vCBSMonoRet: 0
                        }
                    }
                }
            }
        };
        const response = await this.api.gerarXML(req);
        this.handleResponse("testeGerarXml", response);
    }

    async testeValidarXml() {
        const xml = `
        <infNFe>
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
        </infNFe>
        `;

        const response = await this.api.validarXML(xml);
        this.handleResponse("testeValidarXml", response);
    }

}

/**
 * Função principal auto-executável para rodar os testes
 */
(async () => {
    const teste = new Teste();
    console.log("Iniciando testes...");

     await teste.testeValidarXml();
    // ---- DESCOMENTE OS TESTES QUE DESEJA RODAR ----
    // await teste.testeAliquotaMunicipio();
    // await teste.testeAliquotaUf();
    // await teste.testeAliquotaUniao();
    // await teste.testeCbsIbs();
    // await teste.testeCbsIbsMercadorias();
    // await teste.testeClassificacoesTributarias();
    // await teste.testeCsCbsIbs();
    // await teste.testeCsImpostoSeletivo();
    // await teste.testeFundamentosLegais();
    // await teste.testeGerarXml();
    // await teste.testeImpostoSeletivo();
    // await teste.testeIsMercadorias();
    // await teste.testeMunicipios();
    // await teste.testeNbs();
    // await teste.testeNcm();
    // await teste.testePedagio();
    // await teste.testeRegimeGeral();
    // await teste.testeUfs();
    // await teste.testeVersao();


    console.log("\nTestes finalizados.");
})();