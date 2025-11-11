program TesteCalculadoraRTC;

{$APPTYPE CONSOLE} // Define que é uma aplicação de console
{$R *.res}

uses
  System.SysUtils,
  NsCalculadoraRTC; // <-- Importa a sua unit que fizemos

// --- Declaração das Procedures de Teste (para organizar) ---
// (Assim como no seu Module1.vb)

procedure TesteAliquotaMunicipio;
procedure TesteAliquotaUf;
procedure TesteAliquotaUniao;
procedure TesteCbsIbs;
procedure TesteCbsIbsMercadorias;
procedure TesteClassificacoesTributarias;
procedure TesteCsCbsIbs;
procedure TesteCsImpostoSeletivo;
procedure TesteFundamentosLegais;
procedure TesteGerarXml;
procedure TesteImpostoSeletivo;
procedure TesteIsMercadorias;
procedure TesteMunicipios;
procedure TesteNbs;
procedure TesteNcm;
procedure TestePedagio;
procedure TesteRegimeGeral;
procedure TesteUfs;
procedure TesteVersao;
procedure TesteValidarXml;

// --- Implementação dos Testes ---

procedure TesteAliquotaMunicipio;
var
  ns: TNsCalculadoraRTC;
  LResultado: string;
begin
  WriteLn('--- [ TesteAliquotaMunicipio ] ---');
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.AliquotaMunicipio('4314902', '2027-01-01');
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteAliquotaUf;
var
  ns: TNsCalculadoraRTC;
  LResultado: string;
begin
  WriteLn('--- [ TesteAliquotaUf ] ---');
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.AliquotaUf('43', '2027-01-01');
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteAliquotaUniao;
var
  ns: TNsCalculadoraRTC;
  LResultado: string;
begin
  WriteLn('--- [ TesteAliquotaUniao ] ---');
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.AliquotaUniao('2027-01-01');
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteCbsIbs;
var
  ns: TNsCalculadoraRTC;
  LResultado: string;
begin
  WriteLn('--- [ TesteCbsIbs ] ---');
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.CbsIbs('2027-01-01');
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteCbsIbsMercadorias;
var
  ns: TNsCalculadoraRTC;
  LConteudoJson, LResultado: string;
begin
  WriteLn('--- [ TesteCbsIbsMercadorias ] ---');
  // JSON criado na mão, baseado no seu Module1.vb
  LConteudoJson :=
    '{' +
    '  "valorFornecimento": 105,' +
    '  "ajusteValorOperacao": 5,' +
    '  "juros": 5,' +
    '  "multas": 5,' +
    '  "acrescimos": 5,' +
    '  "encargos": 5,' +
    '  "descontosCondicionais": 5,' +
    '  "fretePorDentro": 5,' +
    '  "outrosTributos": 5,' +
    '  "impostoSeletivo": 5,' +
    '  "demaisImportancias": 5,' +
    '  "icms": 5,' +
    '  "iss": 5,' +
    '  "pis": 5,' +
    '  "cofins": 5' +
    '}';
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.CbsIbsMercadorias(LConteudoJson);
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteClassificacoesTributarias;
var
  ns: TNsCalculadoraRTC;
  LResultado: string;
begin
  WriteLn('--- [ TesteClassificacoesTributarias ] ---');
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.ClassificacoesTributarias('1', '2026-01-01');
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteCsCbsIbs;
var
  ns: TNsCalculadoraRTC;
  LResultado: string;
begin
  WriteLn('--- [ TesteCsCbsIbs ] ---');
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.CsCbsIbs('2027-01-01');
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteCsImpostoSeletivo;
var
  ns: TNsCalculadoraRTC;
  LResultado: string;
begin
  WriteLn('--- [ TesteCsImpostoSeletivo ] ---');
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.CsImpostoSeletivo('2027-01-01');
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteFundamentosLegais;
var
  ns: TNsCalculadoraRTC;
  LResultado: string;
begin
  WriteLn('--- [ TesteFundamentosLegais ] ---');
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.FundamentacoesLegais('2027-01-01');
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteGerarXml;
var
  ns: TNsCalculadoraRTC;
  LConteudoJson, LResultado: string;
begin
  WriteLn('--- [ TesteGerarXml ] ---');
  // JSON criado na mão, baseado no seu Module1.vb
  // (Este é um JSON complexo, é apenas um exemplo de como seria)
  LConteudoJson :=
    '{' +
    '  "objetos": [' +
    '    {' +
    '      "nObj": 0,' +
    '      "tribCalc": {' +
    '        "IS": { "CSTIS": 0, "cClassTribIS": "string", "vBCIS": 0, "pIS": 0, "vIS": 0 },' +
    '        "IBSCBS": { "CST": 0, "cClassTrib": "string" }' +
    '      }' +
    '    }' +
    '  ],' +
    '  "total": {' +
    '    "tribCalc": {' +
    '      "ISTot": { "vIS": 0 },' +
    '      "IBSCBSTot": { "vBCIBSCBS": 0 }' +
    '    }' +
    '  }' +
    '}';
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.GerarXml(LConteudoJson);
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteImpostoSeletivo;
var
  ns: TNsCalculadoraRTC;
  LResultado: string;
begin
  WriteLn('--- [ TesteImpostoSeletivo ] ---');
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.ImpostoSeletivo('2027-01-01');
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteIsMercadorias;
var
  ns: TNsCalculadoraRTC;
  LConteudoJson, LResultado: string;
begin
  WriteLn('--- [ TesteIsMercadorias ] ---');
  // JSON criado na mão, baseado no seu Module1.vb
  LConteudoJson :=
    '{' +
    '  "valorIntegralCobrado": 105,' +
    '  "ajusteValorOperacao": 5,' +
    '  "juros": 5,' +
    '  "multas": 5,' +
    '  "acrescimos": 5,' +
    '  "encargos": 5,' +
    '  "descontosCondicionais": 5,' +
    '  "fretePorDentro": 5,' +
    '  "outrosTributos": 5,' +
    '  "demaisImportancias": 5,' +
    '  "icms": 5,' +
    '  "iss": 5,' +
    '  "pis": 5,' +
    '  "cofins": 5,' +
    '  "bonificacao": 5,' +
    '  "devolucaoVendas": 5' +
    '}';
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.IsMercadorias(LConteudoJson);
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteMunicipios;
var
  ns: TNsCalculadoraRTC;
  LResultado: string;
begin
  WriteLn('--- [ TesteMunicipios ] ---');
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.MunicipiosPorUf('RS');
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteNbs;
var
  ns: TNsCalculadoraRTC;
  LResultado: string;
begin
  WriteLn('--- [ TesteNbs ] ---');
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.Nbs('114052200', '2027-01-01');
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteNcm;
var
  ns: TNsCalculadoraRTC;
  LResultado: string;
begin
  WriteLn('--- [ TesteNcm ] ---');
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.Ncm('24021000', '2027-01-01');
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TestePedagio;
var
  ns: TNsCalculadoraRTC;
  LConteudoJson, LResultado: string;
begin
  WriteLn('--- [ TestePedagio ] ---');
  // JSON criado na mão, baseado no seu Module1.vb
  LConteudoJson :=
    '{' +
    '  "dataHoraEmissao": "2027-01-01T09:50:05-03:00",' +
    '  "codigoMunicipioOrigem": 4314902,' +
    '  "ufMunicipioOrigem": "RS",' +
    '  "cst": "000",' +
    '  "baseCalculo": 200,' +
    '  "cClassTrib": "000002",' +
    '  "trechos": [' +
    '    {' +
    '      "numero": 1,' +
    '      "municipio": 4314902,' +
    '      "uf": "RS",' +
    '      "extensao": 10' +
    '    }' +
    '  ]' +
    '}';
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.Pedagio(LConteudoJson);
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteRegimeGeral;
var
  ns: TNsCalculadoraRTC;
  LConteudoJson, LResultado: string;
begin
  WriteLn('--- [ TesteRegimeGeral ] ---');
  // JSON criado na mão, baseado no seu Module1.vb
  LConteudoJson :=
    '{' +
    '  "id": "6194602ea71cbf9431c236de4409d920",' +
    '  "versao": "0.0.1",' +
    '  "dataHoraEmissao": "2026-01-01T09:50:05-03:00",' +
    '  "municipio": 4314902,' +
    '  "uf": "RS",' +
    '  "itens": [' +
    '    {' +
    '      "numero": 1,' +
    '      "ncm": "24021000",' +
    '      "cst": "000",' +
    '      "baseCalculo": 200,' +
    '      "quantidade": 1,' +
    '      "unidade": "LT",' +
    '      "impostoSeletivo": {' +
    '        "cst": "000",' +
    '        "baseCalculo": 200,' +
    '        "quantidade": 1,' +
    '        "unidade": "LT",' +
    '        "impostoInformado": 12,' +
    '        "cClassTrib": "000000"' +
    '      },' +
    '      "tributacaoRegular": {' +
    '        "cst": "000",' +
    '        "cClassTrib": "000000"' +
    '      },' +
    '      "cClassTrib": "000001"' +
    '    }' +
    '  ]' +
    '}';
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.RegimeGeral(LConteudoJson);
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteUfs;
var
  ns: TNsCalculadoraRTC;
  LResultado: string;
begin
  WriteLn('--- [ TesteUfs ] ---');
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.Ufs;
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteVersao;
var
  ns: TNsCalculadoraRTC;
  LResultado: string;
begin
  WriteLn('--- [ TesteVersao ] ---');
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.Versao;
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

procedure TesteValidarXml;
var
  ns: TNsCalculadoraRTC;
  LConteudoXml, LResultado: string;
begin
  WriteLn('--- [ TesteValidarXml ] ---');
  // XML Literals do VB traduzidos para uma string Delphi
  LConteudoXml :=
    '<infNFe>' +
    '  <det nItem="1">' +
    '    <imposto>' +
    '      <IBSCBS>' +
    '        <CST>000</CST>' +
    '        <cClassTrib>000001</cClassTrib>' +
    '        <gIBSCBS>' +
    '          <vBC>200.00</vBC>' +
    '          <gIBSUF>' +
    '            <pIBSUF>0.10</pIBSUF>' +
    '            <vIBSUF>0.20</vIBSUF>' +
    '          </gIBSUF>' +
    '          <gIBSMun>' +
    '            <pIBSMun>0.00</pIBSMun>' +
    '            <vIBSMun>0.00</vIBSMun>' +
    '          </gIBSMun>' +
    '          <gCBS>' +
    '            <pCBS>0.90</pCBS>' +
    '            <vCBS>1.80</vCBS>' +
    '          </gCBS>' +
    '        </gIBSCBS>' +
    '      </IBSCBS>' +
    '    </imposto>' +
    '  </det>' +
    '  <total>' +
    '    <IBSCBSTot>' +
    '      <vBCIBSCBS>200.00</vBCIBSCBS>' +
    '      <gIBS>' +
    '        <gIBSUF>' +
    '          <vDif>0.00</vDif>' +
    '          <vDevTrib>0.00</vDevTrib>' +
    '          <vIBSUF>0.20</vIBSUF>' +
    '        </gIBSUF>' +
    '        <gIBSMun>' +
    '          <vDif>0.00</vDif>' +
    '          <vDevTrib>0.00</vDevTrib>' +
    '          <vIBSMun>0.00</vIBSMun>' +
    '        </gIBSMun>' +
    '        <vIBS>0.20</vIBS>' +
    '        <vCredPres>0.00</vCredPres>' +
    '        <vCredPresCondSus>0.00</vCredPresCondSus>' +
    '      </gIBS>' +
    '      <gCBS>' +
    '        <vDif>0.00</vDif>' +
    '        <vDevTrib>0.00</vDevTrib>' +
    '        <vCBS>1.80</vCBS>' +
    '        <vCredPres>0.00</vCredPres>' +
    '        <vCredPresCondSus>0.00</vCredPresCondSus>' +
    '      </gCBS>' +
    '    </IBSCBSTot>' +
    '  </total>' +
    '</infNFe>';
  ns := TNsCalculadoraRTC.Create;
  try
    LResultado := ns.ValidarXml(LConteudoXml);
    WriteLn(LResultado);
  finally
    ns.Free;
  end;
end;

// --- Ponto de Entrada Principal (Main) ---

begin
  try
    WriteLn('Iniciando testes...');

    // Exatamente como no seu Module1.vb,
    // comente e descomente os testes que desejar

    //TesteAliquotaMunicipio();
    //TesteAliquotaUf();
    //TesteAliquotaUniao();
    //TesteCbsIbs();
    //TesteCbsIbsMercadorias();
    //TesteClassificacoesTributarias();
    //TesteCsCbsIbs();
    //TesteCsImpostoSeletivo();
    //TesteFundamentosLegais();
    //TesteGerarXml();
    //TesteImpostoSeletivo();
    //TesteIsMercadorias();
    //TesteMunicipios();
    //TesteNbs();
    //TesteNcm();
    //TestePedagio();
    //TesteRegimeGeral();
    //TesteUfs();
    //TesteVersao();
    TesteValidarXml(); // Único teste ativo 

    WriteLn('Testes finalizados. Pressione Enter para sair.');
    ReadLn; // Pausa o console 

  except
    on E: Exception do
    begin
      WriteLn(E.ClassName, ': ', E.Message);
      ReadLn; // Pausa em caso de erro
    end;
  end;
end.