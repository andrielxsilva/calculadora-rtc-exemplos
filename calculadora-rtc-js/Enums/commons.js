export const ReqMethod = {
  GET: "GET",
  POST: "POST"
};

export const InternalStatus = {
  NO_RESPONSE: -1,
  UNKNOWN_ERROR: -2,
  VALIDATION_ERROR: -998,
  UNEXPECTED: -999,
};

export const Endpoints = {
  BASE_IS: "base-calculo/is-mercadorias",
  BASE_CIBS: "base-calculo/cbs-ibs-mercadorias",
  CALCULADORA_VALIDADAR_XML: "validar-xml?tipo=nfe&subtipo=grupo",
  CALCULADORA_REGIME_GERAL: "regime-geral",
  CALCULADORA_GERAR_XML: "gerar-xml",
  DADOS_VERSAO: "dados-abertos/versao",
  DADOS_UFS: "dados-abertos/ufs",
  DADOS_MUNICIPIOS: "dados-abertos/ufs/municipios",
  DADOS_SITUACOES_IS: "dados-abertos/situacoes-tributarias/imposto-seletivo",
  DADOS_SITUACOES_CIBS: "dados-abertos/situacoes-tributarias/cbs-ibs",
  DADOS_NCM: "dados-abertos/ncm",
  DADOS_NBS: "dados-abertos/nbs",
  DADOS_FUNDAMENTACOES: "dados-abertos/fundamentacoes-legais",
  DADOS_CCLASSTRIB: "dados-abertos/classificacoes-tributarias/",
  DADOS_CCLASSTRIB_IS: "dados-abertos/classificacoes-tributarias/imposto-seletivo",
  DADOS_CCLASSTRIB_CIBS: "dados-abertos/classificacoes-tributarias/cbs-ibs",
  DADOS_ALIQUOTA_UNIAO: "dados-abertos/aliquota-uniao",
  DADOS_ALIQUOTA_UF: "dados-abertos/aliquota-uf",
  DADOS_ALIQUOTA_MUN: "dados-abertos/aliquota-municipio",
  PEDAGIO: "pedagio",
};

export const EnumUF = {
  AC: 'AC',
  AL: 'AL',
  AP: 'AP',
  AM: 'AM',
  BA: 'BA',
  CE: 'CE',
  DF: 'DF',
  ES: 'ES',
  GO: 'GO',
  MA: 'MA',
  MT: 'MT',
  MS: 'MS',
  MG: 'MG',
  PA: 'PA',
  PB: 'PB',
  PR: 'PR',
  PE: 'PE',
  PI: 'PI',
  RJ: 'RJ',
  RN: 'RN',
  RS: 'RS',
  RO: 'RO',
  RR: 'RR',
  SC: 'SC',
  SP: 'SP',
  SE: 'SE',
  TO: 'TO',
};

export const EnumFormaAplicacao = {
  SUBSTITUICAO: 0,
  ACRESCIMO: 1,
  DECRESCIMO: 2
};