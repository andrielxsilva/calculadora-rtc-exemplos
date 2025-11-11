Imports System.Collections.Generic

Public Class PedagioRet
    Public Property dataHoraEmissao As Object
    Public Property municipioOrigem As Object
    Public Property ufMunicipioOrigem As Object
    Public Property cst As Object
    Public Property baseCalculo As Object
    Public Property extensaoTotal As Object
    Public Property trechos As New List(Of PedagioTrechoRet)()
    Public Property total As PedagioTotal
    Public Property cClassTrib As Object
End Class

Public Class PedagioTrechoRet
    Public Property numero As Object
    Public Property municipio As Object
    Public Property uf As Object
    Public Property baseCalculo As Object
    Public Property extensaoTrecho As Object
    Public Property extensaoTotal As Object
    Public Property cbs As PedagioTributo
    Public Property ibsEstadual As PedagioTributo
    Public Property ibsMunicipal As PedagioTributo
End Class

Public Class PedagioTributo
    Public Property aliquota As Object
    Public Property aliquotaEfetiva As Object
    Public Property tributoCalculado As Object
    Public Property memoriaCalculo As Object
End Class

Public Class PedagioTotal
    Public Property cbsTotal As PedagioTotalTributo
    Public Property ibsEstadualTotal As PedagioTotalTributo
    Public Property ibsMunicipalTotal As PedagioTotalTributo
End Class

Public Class PedagioTotalTributo
    Public Property baseCalculo As Object
    Public Property valorApurado As Object
    Public Property valorDevido As Object
    Public Property valorTributo As Object
    Public Property totalMontanteDesonerado As Object
End Class