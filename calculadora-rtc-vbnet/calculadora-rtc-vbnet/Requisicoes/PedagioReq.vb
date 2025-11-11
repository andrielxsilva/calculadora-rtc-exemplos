Public Class PedagioReq
    Public Property dataHoraEmissao As String
    Public Property codigoMunicipioOrigem As String
    Public Property ufMunicipioOrigem As String
    Public Property cst As String
    Public Property baseCalculo As Decimal?
    Public Property trechos As New List(Of PedagioTrecho)()
    Public Property cClassTrib As String
End Class

Public Class PedagioTrecho
    Public Property numero As Integer?
    Public Property municipio As String
    Public Property uf As String
    Public Property extensao As Decimal?
End Class