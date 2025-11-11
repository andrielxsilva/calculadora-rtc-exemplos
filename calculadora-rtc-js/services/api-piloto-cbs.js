"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.ApiPilotoCbsService = void 0;
const axios_1 = __importDefault(require("axios"));
const validators_1 = require("../validators/validators");
var ReqMethod;
(function (ReqMethod) {
    ReqMethod["GET"] = "GET";
    ReqMethod["POST"] = "POST";
})(ReqMethod || (ReqMethod = {}));
var InternalStatus;
(function (InternalStatus) {
    InternalStatus[InternalStatus["NO_RESPONSE"] = -1] = "NO_RESPONSE";
    InternalStatus[InternalStatus["UNKNOWN_ERROR"] = -2] = "UNKNOWN_ERROR";
    InternalStatus[InternalStatus["VALIDATION_ERROR"] = -998] = "VALIDATION_ERROR";
    InternalStatus[InternalStatus["UNEXPECTED"] = -999] = "UNEXPECTED";
})(InternalStatus || (InternalStatus = {}));
var Endpoints;
(function (Endpoints) {
    Endpoints["BASE_IS"] = "base-calculo/is-mercadorias";
    Endpoints["BASE_CIBS"] = "base-calculo/cbs-ibs-mercadorias";
    Endpoints["CALCULADORA_VALIDADAR_XML"] = "validar-xml?tipo=nfe&subtipo=grupo";
    Endpoints["CALCULADORA_REGIME_GERAL"] = "regime-geral";
    Endpoints["CALCULADORA_GERAR_XML"] = "gerar-xml";
    Endpoints["DADOS_VERSAO"] = "dados-abertos/versao";
    Endpoints["DADOS_UFS"] = "dados-abertos/ufs";
    Endpoints["DADOS_MUNICIPIOS"] = "dados-abertos/ufs/municipios";
    Endpoints["DADOS_SITUACOES_IS"] = "dados-abertos/situacoes-tributarias/imposto-seletivo";
    Endpoints["DADOS_SITUACOES_CIBS"] = "dados-abertos/situacoes-tributarias/cbs-ibs";
    Endpoints["DADOS_NCM"] = "dados-abertos/ncm";
    Endpoints["DADOS_NBS"] = "dados-abertos/nbs";
    Endpoints["DADOS_FUNDAMENTACOES"] = "dados-abertos/fundamentacoes-legais";
    Endpoints["DADOS_CCLASSTRIB"] = "dados-abertos/classificacoes-tributarias/";
    Endpoints["DADOS_CCLASSTRIB_IS"] = "dados-abertos/classificacoes-tributarias/imposto-seletivo";
    Endpoints["DADOS_CCLASSTRIB_CIBS"] = "dados-abertos/classificacoes-tributarias/cbs-ibs";
    Endpoints["DADOS_ALIQUOTA_UNIAO"] = "dados-abertos/aliquota-uniao";
    Endpoints["DADOS_ALIQUOTA_UF"] = "dados-abertos/aliquota-uf";
    Endpoints["DADOS_ALIQUOTA_MUN"] = "dados-abertos/aliquota-municipio";
    Endpoints["PEDAGIO"] = "pedagio";
})(Endpoints || (Endpoints = {}));
class ApiPilotoCbsService {
    constructor() {
        this.api = axios_1.default.create({
            baseURL: "https://piloto-cbs.tributos.gov.br/servico/calculadora-consumo/api/calculadora",
            timeout: 15000,
        });
    }
    async _validateAndRequest(method, path, req, reqValidator, params, headers) {
        try {
            if (method === ReqMethod.POST && reqValidator && req) {
                const erros = reqValidator(req);
                if (erros.length > 0) {
                    return {
                        status: InternalStatus.VALIDATION_ERROR,
                        errors: erros
                    };
                }
            }
            const config = {
                method,
                url: path,
                data: method === ReqMethod.POST ? req : undefined,
                params,
                headers: headers || {}
            };
            const response = await this.api.request(config);
            return {
                status: response.status,
                data: response.data
            };
        }
        catch (error) {
            if (axios_1.default.isAxiosError(error)) {
                if (error.response) {
                    return { status: error.response.status, error: error.response.data };
                }
                if (error.request) {
                    return { status: InternalStatus.NO_RESPONSE, errors: ["Sem resposta do servidor. Verifique sua conexão."] };
                }
                return { status: InternalStatus.UNKNOWN_ERROR, errors: [error.message] };
            }
            return { status: InternalStatus.UNEXPECTED, errors: ["Erro inesperado."] };
        }
    }
    /* ---- Base de Cálculo  ---- */
    calcularBaseDeCalculoIS(req) {
        return this._validateAndRequest(ReqMethod.POST, Endpoints.BASE_IS, req);
    }
    calcularBaseDeCalculoCIBS(req) {
        return this._validateAndRequest(ReqMethod.POST, Endpoints.BASE_CIBS, req);
    }
    /* ---- Calculadora  ---- */
    validarXML(xml) {
        const customHeaders = { 'Content-Type': 'application/xml' };
        return this._validateAndRequest(ReqMethod.POST, Endpoints.CALCULADORA_VALIDADAR_XML, xml, undefined, undefined, customHeaders);
    }
    calcularRegimeGeral(req) {
        return this._validateAndRequest(ReqMethod.POST, Endpoints.CALCULADORA_REGIME_GERAL, req);
    }
    gerarXML(req) {
        return this._validateAndRequest(ReqMethod.POST, Endpoints.CALCULADORA_GERAR_XML, req);
    }
    /* ---- Dados Abertos ---- */
    obterVersao() {
        return this._validateAndRequest(ReqMethod.GET, Endpoints.DADOS_VERSAO);
    }
    obterUfs() {
        return this._validateAndRequest(ReqMethod.GET, Endpoints.DADOS_UFS);
    }
    obterMunicipios(uf) {
        return this._validateAndRequest(ReqMethod.GET, Endpoints.DADOS_MUNICIPIOS, undefined, undefined, { siglaUf: uf });
    }
    obterSituacoesIS(data) {
        return this._validateAndRequest(ReqMethod.GET, Endpoints.DADOS_SITUACOES_IS, undefined, undefined, { data: data });
    }
    obterSituacoesCIBS(data) {
        return this._validateAndRequest(ReqMethod.GET, Endpoints.DADOS_SITUACOES_CIBS, undefined, undefined, { data: data });
    }
    obterNCM(ncm, data) {
        return this._validateAndRequest(ReqMethod.GET, Endpoints.DADOS_NCM, undefined, undefined, { ncm: ncm, data: data });
    }
    obterNBS(nbs, data) {
        return this._validateAndRequest(ReqMethod.GET, Endpoints.DADOS_NBS, undefined, undefined, { nbs: nbs, data: data });
    }
    obterFundamentacoesLegais(data) {
        return this._validateAndRequest(ReqMethod.GET, Endpoints.DADOS_FUNDAMENTACOES, undefined, undefined, { data: data });
    }
    obterClassificacaoTributaria(idSituacaoTributaria, data) {
        return this._validateAndRequest(ReqMethod.GET, Endpoints.DADOS_CCLASSTRIB + `${idSituacaoTributaria}`, undefined, undefined, { idSituacaoTributaria: idSituacaoTributaria, data: data });
    }
    obterClassificacaoTributariaIS(data) {
        return this._validateAndRequest(ReqMethod.GET, Endpoints.DADOS_CCLASSTRIB_IS, undefined, undefined, { data: data });
    }
    obterClassificacaoTributariaCIBS(data) {
        return this._validateAndRequest(ReqMethod.GET, Endpoints.DADOS_CCLASSTRIB_CIBS, undefined, undefined, { data: data });
    }
    obterAliquotaUniao(data) {
        return this._validateAndRequest(ReqMethod.GET, Endpoints.DADOS_ALIQUOTA_UNIAO, undefined, undefined, { data: data });
    }
    obterAliquotaUf(codigoUf, data) {
        return this._validateAndRequest(ReqMethod.GET, Endpoints.DADOS_ALIQUOTA_UF, undefined, undefined, { codigoUf: codigoUf, data: data });
    }
    obterAliquotaMunicipio(codigoMunicipio, data) {
        return this._validateAndRequest(ReqMethod.GET, Endpoints.DADOS_ALIQUOTA_MUN, undefined, undefined, { codigoMunicipio: codigoMunicipio, data: data });
    }
    /* ---- Pedágio  ---- */
    calcularPedagio(req) {
        return this._validateAndRequest(ReqMethod.POST, Endpoints.PEDAGIO, req, validators_1.validatePedagioInput);
    }
}
exports.ApiPilotoCbsService = ApiPilotoCbsService;
