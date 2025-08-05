Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema
Imports System.Text.Json.Serialization



Public Class Company

    <Column("id")>
    Public Property id As Int32

    <Column("company")>
    Public Property CompanyName As String

    <Column("attention_of")>
    Public Property AttentionOf As String

    <Column("city")>
    Public Property City As String

    <Column("telephone")>
    Public Property Telephone As String

    <Column("fax")>
    Public Property Fax As String

    <Column("app_date")>
    Public Property [Date] As Date?

    <Column("software_version")>
    Public Property SoftwareVersion As String

    <Column("offer_no")>
    Public Property OfferNo As String

    <Column("reference")>
    Public Property Reference As String

End Class
'Public Class Company

'    <JsonIgnore>
'    <Key>
'    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
'    <Column("id")>
'    Public Property id As Int32


'    <Required(ErrorMessage:="CompanyName is required.")>
'    <Column("company")>
'    Public Property CompanyName As String

'    <Required(ErrorMessage:="AttentionOf is required.")>
'    <Column("attention_of")>
'    Public Property AttentionOf As String

'    <Required(ErrorMessage:="City is required.")>
'    <Column("city")>
'    Public Property City As String

'    <Required(ErrorMessage:="Telephone is required.")>
'    <Column("telephone")>
'    Public Property Telephone As String

'    <Required(ErrorMessage:="Fax is required.")>
'    <Column("fax")>
'    Public Property Fax As String

'    <Required(ErrorMessage:="Date is required.")>
'    <Column("app_date")>
'    Public Property [Date] As DateTime?

'    <Required(ErrorMessage:="SoftwareVersion is required.")>
'    <Column("software_version")>
'    Public Property SoftwareVersion As String

'    <Required(ErrorMessage:="OfferNo is required.")>
'    <Column("offer_no")>
'    Public Property OfferNo As String

'    <Required(ErrorMessage:="Reference is required.")>
'    <Column("reference")>
'    Public Property Reference As String

'End Class


Public Class CompanyQuery

    <JsonIgnore>
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    <Column("id")>
    Public Property id As Int32


    <Required(ErrorMessage:="CompanyName is required.")>
    <Column("company")>
    Public Property CompanyName As String

    <Required(ErrorMessage:="AttentionOf is required.")>
    <Column("attention_of")>
    Public Property AttentionOf As String

    <Required(ErrorMessage:="City is required.")>
    <Column("city")>
    Public Property City As String

    <Required(ErrorMessage:="Telephone is required.")>
    <Column("telephone")>
    Public Property Telephone As String

    <Required(ErrorMessage:="Fax is required.")>
    <Column("fax")>
    Public Property Fax As String

    <Required(ErrorMessage:="Date is required.")>
    <Column("app_date")>
    Public Property [Date] As Date?

    <Required(ErrorMessage:="SoftwareVersion is required.")>
    <Column("software_version")>
    Public Property SoftwareVersion As String

    <Required(ErrorMessage:="OfferNo is required.")>
    <Column("offer_no")>
    Public Property OfferNo As String

    <Required(ErrorMessage:="Reference is required.")>
    <Column("reference")>
    Public Property Reference As String

End Class
