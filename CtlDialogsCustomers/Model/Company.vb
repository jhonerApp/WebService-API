Imports System.ComponentModel.DataAnnotations

Public Class CompanyQuery

    <Required(ErrorMessage:="CompanyName is required.")>
    Public Property CompanyName As String

    <Required(ErrorMessage:="AttentionOf is required.")>
    Public Property AttentionOf As String

    <Required(ErrorMessage:="City is required.")>
    Public Property City As String

    <Required(ErrorMessage:="Telephone is required.")>
    Public Property Telephone As String

    <Required(ErrorMessage:="Fax is required.")>
    Public Property Fax As String

    <Required(ErrorMessage:="Date is required.")>
    Public Property [Date] As DateTime?

    <Required(ErrorMessage:="SoftwareVersion is required.")>
    Public Property SoftwareVersion As String

    <Required(ErrorMessage:="OfferNo is required.")>
    Public Property OfferNo As String

    <Required(ErrorMessage:="Reference is required.")>
    Public Property Reference As String

End Class

