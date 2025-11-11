unit NsCalculadoraRTC;

interface

uses
  SysUtils, Classes,
  IdBaseComponent, IdComponent, IdTCPConnection, IdTCPClient, IdHTTP, IdURI;

type
  TNsCalculadoraRTC = class
  private
    FClient: TIdHTTP;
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

uses IdSSLOpenSSL;

{ TNsCalculadoraRTC }

constructor TNsCalculadoraRTC.Create(const ABaseUrl: string);
var
  LSSLHandler: TIdSSLIOHandlerSocketOpenSSL;
begin
  inherited Create;
  FBaseUrl := Trim(ABaseUrl); 

  if SysUtils.EndsText('/', FBaseUrl) then
    FBaseUrl := Copy(FBaseUrl, 1, Length(FBaseUrl) - 1);

  FClient := TIdHTTP.Create(nil);
  
  LSSLHandler := TIdSSLIOHandlerSocketOpenSSL.Create(nil);
  FClient.IOHandler := LSSLHandler;
  
  FClient.ConnectTimeout := 30000;
  FClient.ReadTimeout := 30000;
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
  LResponse: string;
begin
  Result := '';
  LContent := nil;
  try
    if LowerCase(ATpConteudo) = 'json' then
      FClient.Request.ContentType := 'application/json'
    else if LowerCase(ATpConteudo) = 'xml' then
      FClient.Request.ContentType := 'application/xml'
    else
      FClient.Request.ContentType := 'text/plain';

    FClient.Request.Charset := 'utf-8';

    if AConteudoAEnviar <> '' then
      LContent := TStringStream.Create(AConteudoAEnviar)
    else
      LContent := TStringStream.Create(''); 

    if UpperCase(AHttpMethod) = 'GET' then
    begin
      LResponse := FClient.Get(AUrl);
    end
    else if UpperCase(AHttpMethod) = 'POST' then
    begin
      LResponse := FClient.Post(AUrl, LContent);
    end
    else
      raise Exception.Create('Método HTTP não suportado: ' + AHttpMethod);

    Result := LResponse;
    
  except
    on E: Exception do
    begin
      Result := '{"status": 500, "detail": "Erro na comunicação: ' + E.Message + '"}';
    end;
  end;

  if Assigned(LContent) then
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
  
  if SysUtils.Trim(LowerCase(LResultado)) = 'true' then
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
    + FClient.URLEncode(ASiglaUf), 'json', 'GET');
end;

function TNsCalculadoraRTC.ImpostoSeletivo(const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('', FBaseUrl + '/dados-abertos/situacoes-tributarias/imposto-seletivo?data='
    + FClient.URLEncode(AData), 'json', 'GET');
end;

function TNsCalculadoraRTC.CbsIbs(const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('', FBaseUrl + '/dados-abertos/situacoes-tributarias/cbs-ibs?data='
    + FClient.URLEncode(AData), 'json', 'GET');
end;

function TNsCalculadoraRTC.Ncm(const ANcm: string; const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('',
    FBaseUrl + '/dados-abertos/ncm?ncm=' + FClient.URLEncode(ANcm) +
    '&data=' + FClient.URLEncode(AData),
    'json', 'GET');
end;

function TNsCalculadoraRTC.Nbs(const ANbs: string; const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('',
    FBaseUrl + '/dados-abertos/nbs?nbs=' + FClient.URLEncode(ANbs) +
    '&data=' + FClient.URLEncode(AData),
    'json', 'GET');
end;

function TNsCalculadoraRTC.FundamentacoesLegais(const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('', FBaseUrl + '/dados-abertos/fundamentacoes-legais?data='
    + FClient.URLEncode(AData), 'json', 'GET');
end;

function TNsCalculadoraRTC.ClassificacoesTributarias(const AIdCst: string; const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('',
    FBaseUrl + '/dados-abertos/classificacoes-tributarias/' + FClient.URLEncode(AIdCst) +
    '?data=' + FClient.URLEncode(AData),
    'json', 'GET');
end;

function TNsCalculadoraRTC.CsImpostoSeletivo(const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('', FBaseUrl + '/dados-abertos/classificacoes-tributarias/imposto-seletivo?data='
    + FClient.URLEncode(AData), 'json', 'GET');
end;

function TNsCalculadoraRTC.CsCbsIbs(const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('', FBaseUrl + '/dados-abertos/classificacoes-tributarias/cbs-ibs?data='
    + FClient.URLEncode(AData), 'json', 'GET');
end;

function TNsCalculadoraRTC.AliquotaUniao(const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('', FBaseUrl + '/dados-abertos/aliquota-uniao?data='
    + FClient.URLEncode(AData), 'json', 'GET');
end;

function TNsCalculadoraRTC.AliquotaUf(const ACodigoUf: string; const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('',
    FBaseUrl + '/dados-abertos/aliquota-uf?codigoUf=' + FClient.URLEncode(ACodigoUf) +
    '&data=' + FClient.URLEncode(AData),
    'json', 'GET');
end;

function TNsCalculadoraRTC.AliquotaMunicipio(const ACodigoMunicipio: string; const AData: string): string;
begin
  Result := EnviaConteudoParaAPI('',
    FBaseUrl + '/dados-abertos/aliquota-municipio?codigoMunicipio=' + FClient.URLEncode(ACodigoMunicipio) +
    '&data=' + FClient.URLEncode(AData),
    'json', 'GET');
end;

end.