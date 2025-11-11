Public Class RegimeGeralReq
    Public Property id As String
    Public Property versao As String
    Public Property dataHoraEmissao As String
    Public Property municipio As String
    Public Property uf As String
    Public Property itens As New List(Of RegimeGeralItem)()
End Class

Public Class RegimeGeralItem
    Public Property numero As Integer?
    Public Property ncm As String
    Public Property nbs As String
    Public Property cst As String
    Public Property baseCalculo As Decimal?
    Public Property quantidade As Decimal?
    Public Property unidade As String
    Public Property impostoSeletivo As RegimeGeralItemImpostoSeletivo
    Public Property tributacaoRegular As RegimeGeralItemTributacaoRegular
    Public Property cClassTrib As String
End Class

Public Class RegimeGeralItemImpostoSeletivo
    Public Property cst As String
    Public Property baseCalculo As Decimal?
    Public Property quantidade As Decimal?
    Public Property unidade As String
    Public Property impostoInformado As Decimal?
    Public Property cClassTrib As String
End Class

Public Class RegimeGeralItemTributacaoRegular
    Public Property cst As String
    Public Property cClassTrib As String
End Class