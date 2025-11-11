Imports System.Net.Http
Imports System.Text
Imports System.Diagnostics
Imports Newtonsoft.Json

Public Class NsCalculadoraRTC

    Public endpoints As Endpoints

    Private Shared ReadOnly handler As New HttpClientHandler() With {
        .ServerCertificateCustomValidationCallback = Function(sender, cert, chain, sslPolicyErrors) True
    }
    Private Shared ReadOnly client As New HttpClient(handler)

    Private Shared ReadOnly jsonSettings As New JsonSerializerSettings With {
        .NullValueHandling = NullValueHandling.Ignore
    }

    Public Sub New()
        Me.endpoints = New Endpoints()
    End Sub

    Private Function EnviaConteudoParaAPI(conteudoAEnviar As String, url As String, tpConteudo As String, httpMethod As String) As String
        Dim content As HttpContent = Nothing
        If Not String.IsNullOrEmpty(conteudoAEnviar) Then
            If tpConteudo.ToLower() = "json" Then
                content = New StringContent(conteudoAEnviar, Encoding.UTF8, "application/json")
            ElseIf tpConteudo.ToLower() = "xml" Then
                content = New StringContent(conteudoAEnviar, Encoding.UTF8, "application/xml")
            Else
                content = New StringContent(conteudoAEnviar, Encoding.UTF8)
            End If
        End If

        Dim response As HttpResponseMessage = Nothing

        Try
            If httpMethod.ToUpper() = "POST" Then
                response = client.PostAsync(url, content).Result
            ElseIf httpMethod.ToUpper() = "GET" Then
                response = client.GetAsync(url).Result
            End If

            response.EnsureSuccessStatusCode()

            Dim result As String = response.Content.ReadAsStringAsync().Result
            Return result

        Catch ex As Exception
            Debug.WriteLine("Erro na comunicação: " & ex.Message)
            If ex.InnerException IsNot Nothing Then
                Debug.WriteLine(ex.InnerException.Message)
            End If
            Return $"{{ ""status"": 500, ""detail"": ""Erro na comunicação: {ex.Message}"" }}"
        End Try
    End Function

    Private Function HandleJsonResponse(Of T)(resultadoString As String, successCheck As Func(Of T, Boolean)) As String
        Try
            Dim retSucesso As T = JsonConvert.DeserializeObject(Of T)(resultadoString)

            If retSucesso IsNot Nothing AndAlso successCheck(retSucesso) Then
                Return JsonConvert.SerializeObject(retSucesso, jsonSettings)
            End If

            Dim retErro As GenericoRet = JsonConvert.DeserializeObject(Of GenericoRet)(resultadoString)
            Return JsonConvert.SerializeObject(retErro, jsonSettings)

        Catch ex As JsonException
            Dim retErro As New GenericoRet With {
                .detail = "Retorno inesperado da API: " & resultadoString
            }
            Return JsonConvert.SerializeObject(retErro, jsonSettings)
        End Try
    End Function

    Private Function HandleJsonListResponse(Of T)(resultadoString As String) As String
        Try
            Dim retSucesso As List(Of T) = JsonConvert.DeserializeObject(Of List(Of T))(resultadoString)

            If retSucesso IsNot Nothing Then
                Return JsonConvert.SerializeObject(retSucesso, jsonSettings)
            End If

            Dim retErro As GenericoRet = JsonConvert.DeserializeObject(Of GenericoRet)(resultadoString)
            Return JsonConvert.SerializeObject(retErro, jsonSettings)

        Catch ex As JsonException
            Dim retErro As New GenericoRet With {
                .detail = "Retorno inesperado da API: " & resultadoString
            }
            Return JsonConvert.SerializeObject(retErro, jsonSettings)
        End Try
    End Function

    Public Function IsMercadorias(conteudoAEnviar As String, Optional tpConteudo As String = "json") As String
        Dim resultadoString As String = EnviaConteudoParaAPI(conteudoAEnviar, Me.endpoints.isMercadorias, tpConteudo, "POST")
        Return HandleJsonResponse(Of GenericoRet)(resultadoString, Function(ret) ret.baseCalculo IsNot Nothing)
    End Function

    Public Function CbsIbsMercadorias(conteudoAEnviar As String, Optional tpConteudo As String = "json") As String
        Dim resultadoString As String = EnviaConteudoParaAPI(conteudoAEnviar, Me.endpoints.cbsIbsMercadorias, tpConteudo, "POST")
        Return HandleJsonResponse(Of GenericoRet)(resultadoString, Function(ret) ret.baseCalculo IsNot Nothing)
    End Function

    Public Function ValidarXml(conteudoAEnviar As String, Optional tpConteudo As String = "xml") As String
        Dim resultadoString As String = EnviaConteudoParaAPI(conteudoAEnviar, Me.endpoints.validarXml, tpConteudo, "POST")

        If Not String.IsNullOrEmpty(resultadoString) AndAlso (resultadoString.ToLower() = "true") Then
            Return "true"
        End If

        Try
            Dim retErro As GenericoRet = JsonConvert.DeserializeObject(Of GenericoRet)(resultadoString)
            Return JsonConvert.SerializeObject(retErro, jsonSettings)
        Catch ex As JsonException
            Dim retErro As New GenericoRet With {
                .detail = "Retorno inesperado da API: " & resultadoString
            }
            Return JsonConvert.SerializeObject(retErro, jsonSettings)
        End Try
    End Function

    Public Function RegimeGeral(conteudoAEnviar As String, Optional tpConteudo As String = "json") As String
        Dim resultadoString As String = EnviaConteudoParaAPI(conteudoAEnviar, Me.endpoints.regimeGeral, tpConteudo, "POST")
        Return HandleJsonResponse(Of RegimeGeralRet)(resultadoString, Function(ret) ret.objetos IsNot Nothing)
    End Function

    Public Function GerarXml(conteudoAEnviar As String, Optional tpConteudo As String = "json") As String
        Dim resultadoString As String = EnviaConteudoParaAPI(conteudoAEnviar, Me.endpoints.gerarXml, tpConteudo, "POST")

        If Not String.IsNullOrWhiteSpace(resultadoString) AndAlso resultadoString.Trim().StartsWith("<") Then
            Return resultadoString
        End If

        Try
            Dim retErro As GenericoRet = JsonConvert.DeserializeObject(Of GenericoRet)(resultadoString)
            Return JsonConvert.SerializeObject(retErro, jsonSettings)
        Catch ex As JsonException
            Dim retErro As New GenericoRet With {
                .detail = "Retorno inesperado da API: " & resultadoString
            }
            Return JsonConvert.SerializeObject(retErro, jsonSettings)
        End Try
    End Function

    Public Function Pedagio(conteudoAEnviar As String, Optional tpConteudo As String = "json") As String
        Dim resultadoString As String = EnviaConteudoParaAPI(conteudoAEnviar, Me.endpoints.pedagio, tpConteudo, "POST")
        Return HandleJsonResponse(Of PedagioRet)(resultadoString, Function(ret) ret.dataHoraEmissao IsNot Nothing)
    End Function

    Public Function Versao() As String
        Dim resultadoString As String = EnviaConteudoParaAPI(Nothing, Me.endpoints.versao, "json", "GET")
        Return HandleJsonResponse(Of VersaoRet)(resultadoString, Function(ret) ret.versaoApp IsNot Nothing)
    End Function

    Public Function Ufs() As String
        Dim resultadoString As String = EnviaConteudoParaAPI(Nothing, Me.endpoints.ufs, "json", "GET")
        Return HandleJsonListResponse(Of UfsRet)(resultadoString)
    End Function

    Public Function MunicipiosPorUf(siglaUf As String) As String
        Dim url As String = Me.endpoints.municipios & "?siglaUf=" & Uri.EscapeDataString(siglaUf)
        Dim resultadoString As String = EnviaConteudoParaAPI(Nothing, url, "json", "GET")
        Return HandleJsonListResponse(Of MunicipiosRet)(resultadoString)
    End Function

    Public Function ImpostoSeletivo(data As String) As String
        Dim url As String = Me.endpoints.impostoSeletivo & "?data=" & Uri.EscapeDataString(data)
        Dim resultadoString As String = EnviaConteudoParaAPI(Nothing, url, "json", "GET")
        Return HandleJsonListResponse(Of ImpostoSeletivoRet)(resultadoString)
    End Function

    Public Function CbsIbs(data As String) As String
        Dim url As String = Me.endpoints.cbsIbs & "?data=" & Uri.EscapeDataString(data)
        Dim resultadoString As String = EnviaConteudoParaAPI(Nothing, url, "json", "GET")
        Return HandleJsonListResponse(Of CbsIbsRet)(resultadoString)
    End Function

    Public Function Ncm(ncmValue As String, data As String) As String
        Dim url As String = Me.endpoints.ncm & "?ncm=" & Uri.EscapeDataString(ncmValue) & "&data=" & Uri.EscapeDataString(data)
        Dim resultadoString As String = EnviaConteudoParaAPI(Nothing, url, "json", "GET")
        Return HandleJsonResponse(Of NcmRet)(resultadoString, Function(ret) ret.tributadoPeloImpostoSeletivo IsNot Nothing)
    End Function

    Public Function Nbs(nbsValue As String, data As String) As String
        Dim url As String = Me.endpoints.nbs & "?nbs=" & Uri.EscapeDataString(nbsValue) & "&data=" & Uri.EscapeDataString(data)
        Dim resultadoString As String = EnviaConteudoParaAPI(Nothing, url, "json", "GET")
        Return HandleJsonResponse(Of NbsRet)(resultadoString, Function(ret) ret.tributadoPeloImpostoSeletivo IsNot Nothing)
    End Function

    Public Function FundamentacoesLegais(data As String) As String
        Dim url As String = Me.endpoints.fundamentacoesLegais & "?data=" & Uri.EscapeDataString(data)
        Dim resultadoString As String = EnviaConteudoParaAPI(Nothing, url, "json", "GET")
        Return HandleJsonListResponse(Of FundamentacoesLegaisRet)(resultadoString)
    End Function

    Public Function ClassificacoesTributarias(idSituacaoTributaria As String, data As String) As String
        Dim url As String = Me.endpoints.classificacoesTributarias & "/" & Uri.EscapeDataString(idSituacaoTributaria) & "?data=" & Uri.EscapeDataString(data)
        Dim resultadoString As String = EnviaConteudoParaAPI(Nothing, url, "json", "GET")
        Return HandleJsonListResponse(Of ClassificacoesTributariasRet)(resultadoString)
    End Function

    Public Function CsImpostoSeletivo(data As String) As String
        Dim url As String = Me.endpoints.csImpostoSeletivo & "?data=" & Uri.EscapeDataString(data)
        Dim resultadoString As String = EnviaConteudoParaAPI(Nothing, url, "json", "GET")
        Return HandleJsonListResponse(Of CsImpostoSeletivoRet)(resultadoString)
    End Function

    Public Function CsCbsIbs(data As String) As String
        Dim url As String = Me.endpoints.csCbsIbs & "?data=" & Uri.EscapeDataString(data)
        Dim resultadoString As String = EnviaConteudoParaAPI(Nothing, url, "json", "GET")
        Return HandleJsonListResponse(Of CsCbsIbsRet)(resultadoString)
    End Function

    Public Function AliquotaUniao(data As String) As String
        Dim url As String = Me.endpoints.aliquotaUniao & "?data=" & Uri.EscapeDataString(data)
        Dim resultadoString As String = EnviaConteudoParaAPI(Nothing, url, "json", "GET")
        Return HandleJsonResponse(Of AliquotaUniaoRet)(resultadoString, Function(ret) ret.aliquotaReferencia IsNot Nothing)
    End Function

    Public Function AliquotaUf(codigoUf As String, data As String) As String
        Dim url As String = Me.endpoints.aliquotaUf & "?codigoUf=" & Uri.EscapeDataString(codigoUf) & "&data=" & Uri.EscapeDataString(data)
        Dim resultadoString As String = EnviaConteudoParaAPI(Nothing, url, "json", "GET")
        Return HandleJsonResponse(Of AliquotaUfRet)(resultadoString, Function(ret) ret.aliquotaReferencia IsNot Nothing)
    End Function

    Public Function AliquotaMunicipio(codigoMunicipio As String, data As String) As String
        Dim url As String = Me.endpoints.aliquotaMunicipio & "?codigoMunicipio=" & Uri.EscapeDataString(codigoMunicipio) & "&data=" & Uri.EscapeDataString(data)
        Dim resultadoString As String = EnviaConteudoParaAPI(Nothing, url, "json", "GET")
        Return HandleJsonResponse(Of AliquotaMunicipioRet)(resultadoString, Function(ret) ret.aliquotaReferencia IsNot Nothing)
    End Function

End Class