"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.validateImpostoSeletivoInput = validateImpostoSeletivoInput;
exports.validateItemOperacaoInput = validateItemOperacaoInput;
exports.validateOperacaoInput = validateOperacaoInput;
exports.validateTributacaoRegularInput = validateTributacaoRegularInput;
exports.validatePedagioInput = validatePedagioInput;
exports.validateTrechoPedagioInput = validateTrechoPedagioInput;
const commons_1 = require("../Enums/commons");
// --- Validadores Auxiliares
function isDigitsOnly(value) {
    return /^\d+$/.test(value);
}
function isLength(value, length) {
    return value.length === length;
}
function isNotEmpty(value) {
    return typeof value === 'string' && value.trim().length > 0;
}
function inRange(value, ini, fim) {
    return value >= ini && value <= fim;
}
// --- Fim Validadores Auxiliares
// --- Validadores Reutilizaveis para Atributos de Interface
function validateDigitsLength(value, length, field) {
    if (!isDigitsOnly(value))
        return `[${field}] deve possuir apenas dígitos numéricos.`;
    if (!isLength(value, length))
        return `[${field}] deve possuir exatamente ${length} dígitos.`;
    return undefined;
}
function validateCST(cst) {
    return validateDigitsLength(cst, 3, "CST");
}
function validateCClassTrib(cClass) {
    return validateDigitsLength(cClass, 6, "cClass");
}
function validateUF(uf) {
    if (!/^[A-Z]{2}$/i.test(uf)) {
        return "[UF] deve possuir exatamente 2 caracteres.";
    }
    if (!Object.values(commons_1.EnumUF).includes(uf)) {
        return "[UF] não localizada na lista.";
    }
    return undefined;
}
function validateNumberNegative(value, field) {
    if (value < 0)
        return `[${field}] não deve ser menor que 0 (zero).`;
    return undefined;
}
function validateRequired(value, field) {
    if (!isNotEmpty(value ?? ''))
        return `[${field}] é obrigatório.`;
    return undefined;
}
function validateRange(value, ini, fim, field) {
    if (!inRange(value, ini, fim))
        return `[${field}] deve estar no intervalo de ${ini} à ${fim}.`;
    return undefined;
}
function pushIfError(err, erros) {
    if (err)
        erros.push(err);
}
// --- Fim Validadores Reutilizáveis
// --- Validação de Interface
function validateImpostoSeletivoInput(item) {
    const erros = [];
    pushIfError(validateCST(item.cst), erros);
    pushIfError(validateNumberNegative(item.baseCalculo, 'baseCalculo'), erros);
    pushIfError(validateNumberNegative(item.quantidade, "quantidade"), erros);
    pushIfError(validateRequired(item.unidade, "unidade"), erros);
    pushIfError(validateNumberNegative(item.impostoInformado, "impostoInformado"), erros);
    pushIfError(validateCClassTrib(item.cClassTrib), erros);
    return erros;
}
function validateItemOperacaoInput(item) {
    const erros = [];
    pushIfError(validateRange(item.numero, 1, 9999999, "numero"), erros);
    pushIfError(validateCST(item.cst), erros);
    pushIfError(validateNumberNegative(item.baseCalculo, 'baseCalculo'), erros);
    if (item.quantidade != null) {
        pushIfError(validateNumberNegative(item.quantidade, "quantidade"), erros);
    }
    if (item.unidade != null) {
        pushIfError(validateRequired(item.unidade, "unidade"), erros);
    }
    if (item.impostoSeletivo != null) {
        const errImpostoSeletivo = validateImpostoSeletivoInput(item.impostoSeletivo);
        errImpostoSeletivo.forEach(err => erros.push(`[impostoSeletivo] - ${err}`));
    }
    if (item.tributacaoRegular != null) {
        const errTributacaoRegular = validateTributacaoRegularInput(item.tributacaoRegular);
        errTributacaoRegular.forEach(err => erros.push(`[tributacaoRegular] - ${err}`));
    }
    pushIfError(validateCClassTrib(item.cClassTrib), erros);
    return erros;
}
function validateOperacaoInput(item) {
    const erros = [];
    pushIfError(validateRequired(item.id, "id"), erros);
    pushIfError(validateRequired(item.versao, "versao"), erros);
    pushIfError(validateRequired(item.dataHoraEmissao, "dataHoraEmissao"), erros);
    pushIfError(validateRange(item.municipio, 1, 9999999, 'municipio'), erros);
    pushIfError(validateUF(item.uf), erros);
    if (item.itens.length == 0) {
        erros.push("[itens] - deve haver pelo menos 1 item.");
    }
    else {
        item.itens.forEach((_item, index) => {
            const itensErr = validateItemOperacaoInput(_item);
            itensErr.forEach(err => erros.push(`[itens][${index}] - ${err}`));
        });
    }
    return erros;
}
function validateTributacaoRegularInput(item) {
    const erros = [];
    pushIfError(validateCST(item.cst), erros);
    pushIfError(validateCClassTrib(item.cClassTrib), erros);
    return erros;
}
function validatePedagioInput(item) {
    const erros = [];
    pushIfError(validateRequired(item.dataHoraEmissao, "dataHoraEmissao"), erros);
    pushIfError(validateRange(item.codigoMunicipioOrigem, 1, 9999999, "codigoMunicipioOrigem"), erros);
    pushIfError(validateUF(item.ufMunicipioOrigem), erros);
    pushIfError(validateCST(item.cst), erros);
    pushIfError(validateNumberNegative(item.baseCalculo, "baseCalculo"), erros);
    if (item.trechos.length == 0) {
        erros.push("[trechos] - deve haver pelo menos 1 item.");
    }
    else {
        item.trechos.forEach((_item, index) => {
            const itensErr = validateTrechoPedagioInput(_item);
            itensErr.forEach(err => erros.push(`[trechos][${index}] - ${err}`));
        });
    }
    pushIfError(validateCClassTrib(item.cClassTrib), erros);
    return erros;
}
function validateTrechoPedagioInput(item) {
    const erros = [];
    pushIfError(validateNumberNegative(item.numero, "numero"), erros);
    pushIfError(validateRange(item.municipio, 1, 9999999, "municipio"), erros);
    pushIfError(validateUF(item.uf), erros);
    pushIfError(validateNumberNegative(item.extensao, "extensao"), erros);
    return erros;
}
