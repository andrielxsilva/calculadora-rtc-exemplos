  program TestClient;

{$APPTYPE CONSOLE}

uses
  System.SysUtils,
  System.JSON,
  NsCalculadoraRTC in 'C:\Users\andri\OneDrive\Documentos\Embarcadero\Studio\Projects\NsCalculadoraRTC.pas';

// Importa a Unit

// URL base da sua API
const
  BASE_URL_API = 'http://localhost:5000/rtc'; // <<-- MUDE AQUI

// ----- Funções de Teste -----

procedure TesteAliquotaMunicipio(ANs: TNsCalculadoraRTC);
var
  LResultado: string;
begin
  Writeln('--- [ TesteAliquotaMunicipio ] ---');
  [cite_start]LResultado := ANs.AliquotaMunicipio('4314902', '2027-01-01'); [cite: 4]
  Writeln(LResultado);
end;

procedure TesteCbsIbsMercadorias(ANs: TNsCalculadoraRTC);
var
  LConteudoJson: string;
  LRetorno: string;
begin
  Writeln('--- [ TesteCbsIbsMercadorias ] ---');

  // Montagem manual do JSON
  // (Você pode usar TJSONObject.Create.AddPair... se preferir)
  LConteudoJson := Format(
    '{' +
    '  "valorFornecimento": %f, ' +
    '  "ajusteValorOperacao": %f, ' +
    '  "juros": %f, ' +
    '  "multas": %f, ' +
    '  "acrescimos": %f, 'CbsIbsMercadoriasReq
    '  "encargos": %f, ' +
    '  "descontosCondicionais": %f, ' +
    '  "fretePorDentro": %f, ' +
    '  "outrosTributos": %f, ' +
    '  "impostoSeletivo": %f, ' +
    '  "demaisImportancias": %f, ' +
    '  "icms": %f, ' +
    '  "iss": %f, ' +
    '  "pis": %f, ' +
    '  "cofins": %f ' +
    '}',
    [
      105.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0
    ]
  ); [cite_start]// [cite: 7, 8]

  // O TJson.Format é opcional, apenas para "embelezar" o JSON
  // antes de enviar, mas a API aceita sem isso.
  // Writeln('Enviando: ' + TJson.Format(LConteudoJson));

  LRetorno := ANs.CbsIbsMercadorias(LConteudoJson);
  Writeln(LRetorno);
end;

procedure TesteValidarXml(ANs: TNsCalculadoraRTC);
var
  LXml: string;
  LRetorno: string;
begin
  Writeln('--- [ TesteValidarXml ] ---');

  [cite_start]// Em Delphi, o XML é montado como string [cite: 34]
  LXml :=
    '<infNFe>' +
    '  <det nItem="1">' +
    '    <imposto>' +
    '      <IBSCBS>' +
    [cite_start]'<CST>000</CST>' + [cite: 35]
    [cite_start]'        <cClassTrib>000001</cClassTrib>' + [cite: 36]
    '        <gIBSCBS>' +
    '          <vBC>200.00</vBC>' +
    [cite_start]'          <gIBSUF><pIBSUF>0.10</pIBSUF><vIBSUF>0.20</vIBSUF></gIBSUF>' + [cite: 37, 38]
    [cite_start]'          <gIBSMun><pIBSMun>0.00</pIBSMun><vIBSMun>0.00</vIBSMun></gIBSMun>' + [cite: 39, 40]
    [cite_start]'          <gCBS><pCBS>0.90</pCBS><vCBS>1.80</vCBS></gCBS>' + [cite: 41, 42]
    [cite_start]'        </gIBSCBS>' + [cite: 43]
    '      </IBSCBS>' +
    [cite_start]'    </imposto>' + [cite: 44]
    '  </det>' +
    '  <total>' +
    [cite_start]'    <IBSCBSTot>' + [cite: 45]
    '      <vBCIBSCBS>200.00</vBCIBSCBS>' +
    '      <gIBS>' +
    [cite_start]'        <gIBSUF><vDif>0.00</vDif><vDevTrib>0.00</vDevTrib><vIBSUF>0.20</vIBSUF></gIBSUF>' + [cite: 46, 47, 48]
    [cite_start]'        <gIBSMun><vDif>0.00</vDif><vDevTrib>0.00</vDevTrib><vIBSMun>0.00</vIBSMun></gIBSMun>' + [cite: 48, 49, 50]
    [cite_start]'        <vIBS>0.20</vIBS><vCredPres>0.00</vCredPres><vCredPresCondSus>0.00</vCredPresCondSus>' + [cite: 51, 52]
    '      </gIBS>' +
    [cite_start]'      <gCBS><vDif>0.00</vDif><vDevTrib>0.00</vDevTrib><vCBS>1.80</vCBS><vCredPres>0.00</vCredPres><vCredPresCondSus>0.00</vCredPresCondSus></gCBS>' + [cite: 52, 53, 54, 55]
    '    </IBSCBSTot>' +
    [cite_start]'  </total>' + [cite: 56]
    '</infNFe>';

  LRetorno := ANs.ValidarXml(LXml);
  Writeln(LRetorno);
end;

procedure TesteVersao(ANs: TNsCalculadoraRTC);
var
  LResposta: string;
begin
  Writeln('--- [ TesteVersao ] ---');
  LResposta := ANs.Versao;
  Writeln(LResposta);
end;

// ... (definição das outras procedures de teste) ...

// ----- Ponto de Entrada (Main) -----
var
  LNs: TNsCalculadoraRTC;
begin
  try
    // Cria uma instância do cliente
    LNs := TNsCalculadoraRTC.Create(BASE_URL_API);

    Writeln('Iniciando testes...');

    // Descomente os testes que deseja executar
    //TesteAliquotaMunicipio(LNs);
    //TesteCbsIbsMercadorias(LNs);
    TesteVersao(LNs);
    [cite_start]TesteValidarXml(LNs); [cite: 3]

    [cite_start]Writeln('Testes finalizados. Pressione Enter para sair.'); [cite: 3, 4]
    Readln;

  finally
    LNs.Free;
  end;
except
  on E: Exception do
    Writeln(E.ClassName, ': ', E.Message);
end.
end.
