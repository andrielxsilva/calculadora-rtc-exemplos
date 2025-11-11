Imports System.Collections.Generic

Public Class RegimeGeralGIBSUF
    Public Property pIBSUF As Object
    Public Property vIBSUF As Object
    Public Property memoriaCalculo As Object
End Class

Public Class RegimeGeralGIBSMun
    Public Property pIBSMun As Object
    Public Property vIBSMun As Object
    Public Property memoriaCalculo As Object
End Class

Public Class RegimeGeralGgCBS
    Public Property pCBS As Object
    Public Property vCBS As Object
    Public Property memoriaCalculo As Object
End Class

Public Class RegimeGeralGIBSCBS
    Public Property vBC As Object
    Public Property gIBSUF As RegimeGeralGIBSUF
    Public Property gIBSMun As RegimeGeralGIBSMun
    Public Property gCBS As RegimeGeralGgCBS
End Class

Public Class RegimeGeralIBSCBS
    Public Property CST As Object
    Public Property cClassTrib As Object
    Public Property gIBSCBS As RegimeGeralGIBSCBS
End Class

Public Class RegimeGeralTribCalc
    Public Property IBSCBS As RegimeGeralIBSCBS
End Class

Public Class RegimeGeralObjeto
    Public Property nObj As Object
    Public Property tribCalc As RegimeGeralTribCalc
End Class

Public Class RegimeGeralIBSUFtot
    Public Property vDif As Object
    Public Property vDevTrib As Object
    Public Property vIBSUF As Object
End Class

Public Class RegimeGeralIBSMuntot
    Public Property vDif As Object
    Public Property vDevTrib As Object
    Public Property vIBSMun As Object
End Class

Public Class RegimeGeralGIBS
    Public Property gIBSUF As RegimeGeralIBSUFtot
    Public Property gIBSMun As RegimeGeralIBSMuntot
    Public Property vIBS As Object
    Public Property vCredPres As Object
    Public Property vCredPresCondSus As Object
End Class

Public Class RegimeGeralGCBStot
    Public Property vDif As Object
    Public Property vDevTrib As Object
    Public Property vCBS As Object
    Public Property vCredPres As Object
    Public Property vCredPresCondSus As Object
End Class

Public Class RegimeGeralIBSCBSTot
    Public Property vBCIBSCBS As Object
    Public Property gIBS As RegimeGeralGIBS
    Public Property gCBS As RegimeGeralGCBStot
End Class

Public Class RegimeGeralTotalTribCalc
    Public Property IBSCBSTot As RegimeGeralIBSCBSTot
End Class

Public Class RegimeGeralTotal
    Public Property tribCalc As RegimeGeralTotalTribCalc
End Class

Public Class RegimeGeralRet
    Public Property objetos As New List(Of RegimeGeralObjeto)()
    Public Property total As RegimeGeralTotal
End Class