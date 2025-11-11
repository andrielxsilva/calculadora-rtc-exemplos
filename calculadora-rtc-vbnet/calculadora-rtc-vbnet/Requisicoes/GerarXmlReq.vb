Imports System.Collections.Generic

' Todas as classes do GerarXmlReq em um único arquivo VB.NET

Public Class GerarXmlReq
    Public Property objetos As New List(Of GerarXmlObjeto)()
    Public Property total As GerarXmlTotal
End Class

Public Class GerarXmlObjeto
    Public Property nObj As String
    Public Property tribCalc As GerarXmlTribCalc
End Class

Public Class GerarXmlTribCalc
    Public Property [IS] As GerarXmlIS ' Usando colchetes por ser uma palavra-chave
    Public Property IBSCBS As GerarXmlIBSCBS
End Class

Public Class GerarXmlIS
    Public Property CSTIS As String
    Public Property cClassTribIS As String
    Public Property vBCIS As Decimal?
    Public Property pIS As Decimal?
    Public Property pISEspec As Decimal?
    Public Property uTrib As String
    Public Property qTrib As Decimal?
    Public Property vIS As Decimal?
    Public Property memoriaCalculo As Object
End Class

Public Class GerarXmlIBSCBS
    Public Property CST As String
    Public Property cClassTrib As String
    Public Property gIBSCBS As GerarXmlGIBSCBS
    Public Property gIBSCBSMono As GerarXmlGIBSCBSMono
    Public Property gTransfCred As GerarXmlGTransfCred
    Public Property gCredPresIBSZFM As GerarXmlGCredPresIBSZFM
End Class

Public Class GerarXmlGIBSCBS
    Public Property vBC As Decimal?
    Public Property gIBSUF As GerarXmlGIBSUF
    Public Property gIBSMun As GerarXmlGIBSMun
    Public Property gCBS As GerarXmlGCBSItem
    Public Property gTribRegular As GerarXmlGTribRegular
    Public Property gIBSCredPres As GerarXmlGIBSCredPres
    Public Property gCBSCredPres As GerarXmlGCBSCredPres
    Public Property gTribCompraGov As GerarXmlGTribCompraGov
End Class

Public Class GerarXmlGIBSUF
    Public Property pIBSUF As Decimal?
    Public Property gDif As Object
    Public Property gDevTrib As Object
    Public Property gRed As Object
    Public Property vIBSUF As Decimal?
    Public Property memoriaCalculo As Object
End Class

Public Class GerarXmlGIBSMun
    Public Property pIBSMun As Decimal?
    Public Property gDif As Object
    Public Property gDevTrib As Object
    Public Property gRed As Object
    Public Property vIBSMun As Decimal?
    Public Property memoriaCalculo As Object
End Class

Public Class GerarXmlGCBSItem
    Public Property pCBS As Decimal?
    Public Property gDif As Object
    Public Property gDevTrib As Object
    Public Property gRed As Object
    Public Property vCBS As Decimal?
    Public Property memoriaCalculo As Object
End Class

Public Class GerarXmlGTribRegular
    Public Property CSTReg As String
    Public Property cClassTribReg As String
    Public Property pAliqEfetRegIBSUF As Decimal?
    Public Property vTribRegIBSUF As Decimal?
    Public Property pAliqEfetRegIBSMun As Decimal?
    Public Property vTribRegIBSMun As Decimal?
    Public Property pAliqEfetRegCBS As Decimal?
    Public Property vTribRegCBS As Decimal?
End Class

Public Class GerarXmlGIBSCredPres
    Public Property cCredPres As String
    Public Property pCredPres As Decimal?
    Public Property vCredPres As Decimal?
    Public Property vCredPresCondSus As Decimal?
End Class

Public Class GerarXmlGCBSCredPres
    Public Property cCredPres As String
    Public Property pCredPres As Decimal?
    Public Property vCredPres As Decimal?
    Public Property vCredPresCondSus As Decimal?
End Class

Public Class GerarXmlGTribCompraGov
    Public Property pAliqIBSUF As Decimal?
    Public Property vTribIBSUF As Decimal?
    Public Property pAliqIBSMun As Decimal?
    Public Property vTribIBSMun As Decimal?
    Public Property pAliqCBS As Decimal?
    Public Property vTribCBS As Decimal?
End Class

Public Class GerarXmlGIBSCBSMono
    Public Property qBCMono As Decimal?
    Public Property adRemIBS As Decimal?
    Public Property adRemCBS As Decimal?
    Public Property vIBSMono As Decimal?
    Public Property vCBSMono As Decimal?
    Public Property qBCMonoReten As Decimal?
    Public Property adRemIBSReten As Decimal?
    Public Property vIBSMonoReten As Decimal?
    Public Property adRemCBSReten As Decimal?
    Public Property vCBSMonoReten As Decimal?
    Public Property qBCMonoRet As Decimal?
    Public Property adRemIBSRet As Decimal?
    Public Property vIBSMonoRet As Decimal?
    Public Property adRemCBSRet As Decimal?
    Public Property vCBSMonoRet As Decimal?
    Public Property pDifIBS As Decimal?
    Public Property vIBSMonoDif As Decimal?
    Public Property pDifCBS As Decimal?
    Public Property vCBSMonoDif As Decimal?
    Public Property vTotIBSMonoItem As Decimal?
    Public Property vTotCBSMonoItem As Decimal?
End Class

Public Class GerarXmlGTransfCred
    Public Property vIBS As Decimal?
    Public Property vCBS As Decimal?
End Class

Public Class GerarXmlGCredPresIBSZFM
    Public Property tpCredPresIBSZFM As String
    Public Property vCredPresIBSZFM As Decimal?
End Class

Public Class GerarXmlTotal
    Public Property tribCalc As GerarXmlTotalTribCalc
End Class

Public Class GerarXmlTotalTribCalc
    Public Property ISTot As GerarXmlISTot
    Public Property IBSCBSTot As GerarXmlIBSCBSTot
End Class

Public Class GerarXmlISTot
    Public Property vIS As Decimal?
End Class

Public Class GerarXmlIBSCBSTot
    Public Property vBCIBSCBS As Decimal?
    Public Property gIBS As GerarXmlGIBSTot
    Public Property gCBS As GerarXmlGCBSSubTot
    Public Property gMono As GerarXmlGMono
End Class

Public Class GerarXmlGIBSTot
    Public Property gIBSUF As GerarXmlGIBSUFTot
    Public Property gIBSMun As GerarXmlGIBSMunTot
    Public Property vIBS As Decimal?
    Public Property vCredPres As Decimal?
    Public Property vCredPresCondSus As Decimal?
End Class

Public Class GerarXmlGCBSSubTot
    Public Property vDif As Decimal?
    Public Property vDevTrib As Decimal?
    Public Property vCBS As Decimal?
    Public Property vCredPres As Decimal?
    Public Property vCredPresCondSus As Decimal?
End Class

Public Class GerarXmlGMono
    Public Property vIBSMono As Decimal?
    Public Property vCBSMono As Decimal?
    Public Property vIBSMonoReten As Decimal?
    Public Property vCBSMonoReten As Decimal?
    Public Property vIBSMonoRet As Decimal?
    Public Property vCBSMonoRet As Decimal?
End Class

Public Class GerarXmlGIBSUFTot
    Public Property vDif As Decimal?
    Public Property vDevTrib As Decimal?
    Public Property vIBSUF As Decimal?
End Class

Public Class GerarXmlGIBSMunTot
    Public Property vDif As Decimal?
    Public Property vDevTrib As Decimal?
    Public Property vIBSMun As Decimal?
End Class