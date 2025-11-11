unit NsCalculadoraRTC;

interface

uses
  System.SysUtils, System.Classes,
  System.Net.HttpClient,    // THTTPClient
  System.NetEncoding,      // TNetEncoding & TEncoding.UTF8
  System.Net.Mime,
  System.JSON;

type
  TNsCalculadoraRTC = class
  private
    FClient: THTTPClient;
    FBaseUrl: string;

    function EnviaConteudoParaAPI(const AConteudoAEnviar: string;
      const AUrl: string; const ATpConteudo: string;
      const AHttpMethod: string): string;
  public
    constructor Create(const ABaseUrl: string = 'https://piloto-cbs.tributos.gov.br/servico/calculadora-consumo/api/calculadora');
    destructor Destroy; override;

    function IsMercadorias(const AConteudoJson: string): string;
    function CbsIbsMercadorias(const AConteudoJson: string): string;
    function ValidarXml(const AConteudoXml: string): string;
    function RegimeGeral(const AConteudoJson: string): string;
    function GerarXml(const AConteudoJson: string): string;
    function Pedagio(const AConteudoJson: string): string;

    function Versao: string;
    function Ufs: string;
    function MunicipiosPorUf(const ASiglaUf: string): string;
    function ImpostoSeletivo(const AData: string): string;
    function CbsIbs(const AData: string): string;
    function Ncm(const ANcm: string; const AData: string): string;
    function Nbs(const ANbs: string; const AData: string): string;
    function FundamentacoesLegais(const AData: string): string;
    function ClassificacoesTributarias(const AIdCst: string; const AData: string): string;
    function CsImpostoSeletivo(const AData: string): string;
    function CsCbsIbs(const AData: string): string;
    function AliquotaUniao(const AData: string): string;
    function AliquotaUf(const ACodigoUf: string; const AData: string): string;
    function AliquotaMunicipio(const ACodigoMunicipio: string; const AData: string): string;
  end;

implementation

{ TNsCalculadoraRTC }

constructor TNsCalculadoraRTC.Create(const ABaseUrl: string);
begin
  inherited Create;
  FBaseUrl := ABaseUrl.Trim;
  if FBaseUrl.EndsWith('/') then
    FBaseUrl := FBaseUrl.Substring(0, FBaseUrl.Length - 1);

  FClient := THTTPClient.Create;
  // opcional: timeout, user-agent etc
  // FClient.ConnectionTimeout := 30000;
  // FClient.ResponseTimeout := 30000;
end;

destructor TNsCalculadoraRTC.Destroy;
begin
  FClient.Free;
  inherited;
end;

function TNsCalculadoraRTC.EnviaConteudoParaAPI(const AConteudoAEnviar: string;
  const AUrl: string; const ATpConteudo: string;
  const AHttpMethod: string): string;
var
  LContent: TStringStream;
  LResponse: IHTTPResponse;
  LContentType: string;
begin
  Result := '';
  LContent := nil;
  try
    // detecta content type
    if ATpConteudo.ToLower = 'json' then
      LContentType := 'application/json'
    else if ATpConteudo.ToLower = 'xml' then
      LContentType := 'application/xml'
    else
      LContentType := 'text/plain';

    // se houver body, cria TStringStream com UTF8
    if AConteudoAEnviar <> '' then
      LContent := TStringStream.Create(AConteudoAEnviar, TEncoding.UTF8);

    if AHttpMethod.ToUpper = 'GET' then
    begin
      LResponse := FClient.Get(AUrl);
    end
    else if AHttpMethod.ToUpper = 'POST' then
    begin
      // usa overload que recebe TStream; se LContent = nil, envia body vazio
      if Assigned(LContent) then
        LResponse := FClient.Post(AUrl, LContent)   // envia conteúdo
      else
        LResponse := FClient.Post(AUrl, TStringStream.Create('', TEncoding.UTF8)); // body vazio
    end
    else
      raise Exception.Create('Método HTTP não suportado: ' + AHttpMethod);

    Result := LResponse.ContentAsString(TEncoding.UTF8);
  except
    on E: Exception do
    begin
      Result := TJSONObject.Create
        .AddPair('status', TJSONNumber.Create(500))
        .AddPair('detail', 'Erro na comunicação: ' + E.Message)
        .ToString;
    end;
  end;

  LContent.Free;
end;

function TNsCalculadoraRTC.IsMercadorias(const AConteudoJson: string): string;
begin
  Result := EnviaConteudoParaAPI(AConteudoJson, FBaseUrl + '/base-calculo/is-mercadorias', 'json', 'POST');
end;

function TNsCalculadoraRTC.CbsIbsMercadorias(const AConteudoJson: string): string;
begin
  Result := EnviaConteudoParaAPI(AConteudoJson, FBaseUrl + '/base-calculo/cbs-ibs-mercadorias', 'json', 'POST');
end;

function TNsCalculadoraRTC.ValidarXml(const AConteudoXml: string): string;
var
  LResultado: string;
begin
  LResultado := EnviaConteudoParaAPI(AConteudoXml, FBaseUrl + '/validar-xml?tipo=nfe&subtipo=grupo', 'xml', 'POST');
  if LResultado.Trim.ToLower = 'true' then
    Result := 'true'
  else
    Result := LResultado;
end;

function TNsCalculadoraRTC.RegimeGeral(const AConteudoJson: string): string;
begin
  Result := EnviaConteudoParaAPI(AConteudoJson, FBaseUrl + '/regime-geral', 'json', 'POST');
end;

function TNsCalculadoraRTC.GerarXml(const AConteudoJson: string): string;
begin
  Result := EnviaConteudoParaAPI(AConteudoJson, FBaseUrl + '/gerarxml', 'json', 'POST');
end;

function TNsCalculadoraRTC.Pedagio(const AConteudoJson: string): string;
begin
  Result := EnviaConteudoParaAPI(AConteudoJson, FBaseUrl + '/pedagio', 'json', 'POST');
end;

function TNsCalculadoraRTC.Versao: string;
begin
  Result := EnviaConteudoParaAPI('', FBaseUrl + '/dados-abertos/versao', 'json', 'GET');
end;

function TNsCalculadoraRTC.Ufs: string;
begin
  Result := EnviaConteudoParaAPI('', FBaseUrl + '/dados-abertos/ufs', 'json', 'GET');
end;

function TNsCalculadoraRTC.MunicipiosPorUf(const ASiglaUf: string): string;
begin
  Result := EnviaConteudoParaAPI('', FBaseUrl + '/dados-abertos/ufs/municipios?siglaUf='
    + TNetEncoding.URL.Encode(ASiglaUf), 'json', 'GET');
end;

function TNsCalculadoraRTC.ImpostoSeletivo(const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('', FBaseUrl + '/dados-abertos/situacoes-tributarias/imposto-seletivo?data='
    + TNetEncoding.URL.Encode(AData), 'json', 'GET');
end;

function TNsCalculadoraRTC.CbsIbs(const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('', FBaseUrl + '/dados-abertos/situacoes-tributarias/cbs-ibs?data='
    + TNetEncoding.URL.Encode(AData), 'json', 'GET');
end;

function TNsCalculadoraRTC.Ncm(const ANcm: string; const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('',
    FBaseUrl + '/dados-abertos/ncm?ncm=' + TNetEncoding.URL.Encode(ANcm) +
    '&data=' + TNetEncoding.URL.Encode(AData),
    'json', 'GET');
end;

function TNsCalculadoraRTC.Nbs(const ANbs: string; const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('',
    FBaseUrl + '/dados-abertos/nbs?nbs=' + TNetEncoding.URL.Encode(ANbs) +
    '&data=' + TNetEncoding.URL.Encode(AData),
    'json', 'GET');
end;

function TNsCalculadoraRTC.FundamentacoesLegais(const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('', FBaseUrl + '/dados-abertos/fundamentacoes-legais?data='
    + TNetEncoding.URL.Encode(AData), 'json', 'GET');
end;

function TNsCalculadoraRTC.ClassificacoesTributarias(const AIdCst: string; const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('',
    FBaseUrl + '/dados-abertos/classificacoes-tributarias/' + TNetEncoding.URL.Encode(AIdCst) +
    '?data=' + TNetEncoding.URL.Encode(AData),
    'json', 'GET');
end;

function TNsCalculadoraRTC.CsImpostoSeletivo(const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('', FBaseUrl + '/dados-abertos/classificacoes-tributarias/imposto-seletivo?data'
    + TNetEncoding.URL.Encode(AData), 'json', 'GET');
end;

function TNsCalculadoraRTC.CsCbsIbs(const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('', FBaseUrl + '/dados-abertos/classificacoes-tributarias/cbs-ibs?data='
    + TNetEncoding.URL.Encode(AData), 'json', 'GET');
end;

function TNsCalculadoraRTC.AliquotaUniao(const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('', FBaseUrl + '/dados-abertos/aliquota-uniao?data='
    + TNetEncoding.URL.Encode(AData), 'json', 'GET');
end;

function TNsCalculadoraRTC.AliquotaUf(const ACodigoUf: string; const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('',
    FBaseUrl + '/dados-abertos/aliquota-uf?codigoUf=' + TNetEncoding.URL.Encode(ACodigoUf) +
    '&data=' + TNetEncoding.URL.Encode(AData),
    'json', 'GET');
end;

function TNsCalculadoraRTC.AliquotaMunicipio(const ACodigoMunicipio: string; const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('',
    FBaseUrl + '/dados-abertos/aliquota-municipio?codigoMunicipio=' + TNetEncoding.URL.Encode(ACodigoMunicipio) +
    '&data=' + TNetEncoding.URL.Encode(AData),
    'json', 'GET');
end;

end.

