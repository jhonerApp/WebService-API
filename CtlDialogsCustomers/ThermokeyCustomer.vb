Imports Cardano.Database
Imports DocumentFormat.OpenXml
Imports DocumentFormat.OpenXml.Office2010.Excel
Imports DocumentFormat.OpenXml.Packaging
Imports DocumentFormat.OpenXml.Spreadsheet
Imports Microsoft.EntityFrameworkCore
Imports System.IO

Public Class ThermokeyCustomer

    Dim dbService As New DatabaseService()

    Public Function SaveCustomerDetails(comp As CompanyQuery) As Boolean

        Try

            Using context As New AppDbContext()

                Dim count As Integer = context.company.Count()

                If count > 0 Then
                    Return False
                End If

                Dim company As New Company With {
                .CompanyName = comp.CompanyName,
                .AttentionOf = comp.AttentionOf,
                .City = comp.City,
                .Telephone = comp.Telephone,
                .Fax = comp.Fax,
                .Date = comp.Date,
                .SoftwareVersion = comp.SoftwareVersion,
                .OfferNo = comp.OfferNo,
                .Reference = comp.Reference
                  }

                dbService.SaveCompany(company)
                Return True

            End Using

        Catch ex As Exception
            Console.WriteLine("Error saving customer details: " & ex.Message)

            If ex.InnerException IsNot Nothing Then
                Console.WriteLine("Inner Exception: " & ex.InnerException.Message)
            End If

            If ex.InnerException?.InnerException IsNot Nothing Then
                Console.WriteLine("Deeper Inner Exception: " & ex.InnerException.InnerException.Message)
            End If

            Return False
        End Try
    End Function

    Public Function GetCustomerDetails() As List(Of Company)

        Dim companies As New List(Of Company)()
        Try

            Dim allCustomers As List(Of Company) = dbService.GetAllCompany()
            Return allCustomers

        Catch ex As Exception
            Console.WriteLine("Error retrieving customer details: " & ex.Message)
        End Try
        Return New List(Of Company)()
    End Function

    Public Function UpdateCustomerDetails(id As Integer, comp As CompanyQuery) As Company
        Try

            Using context As New AppDbContext()

                Dim company = context.company.Find(id)

                If company Is Nothing Then
                    Return Nothing
                End If

                company.CompanyName = comp.CompanyName
                company.AttentionOf = comp.AttentionOf
                company.City = comp.City
                company.Telephone = comp.Telephone
                company.Fax = comp.Fax
                company.Date = DateTime.SpecifyKind(comp.Date.Value, DateTimeKind.Utc)
                company.SoftwareVersion = comp.SoftwareVersion
                company.OfferNo = comp.OfferNo
                company.Reference = comp.Reference

                dbService.UpdateCompany(company)
                Return company

            End Using

        Catch ex As Exception
            Console.WriteLine("Error retrieving customer details: " & ex.Message)
            Return Nothing
        End Try
    End Function
End Class
