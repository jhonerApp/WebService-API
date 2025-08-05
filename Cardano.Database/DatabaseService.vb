Imports Microsoft.EntityFrameworkCore

Public Class DatabaseService
    Implements IDatabaseService

    Public Sub UpdateCompany(company As Company) Implements IDatabaseService.UpdateCompany
        Using context As New AppDbContext()
            context.Entry(company).State = EntityState.Modified
            context.SaveChanges()
        End Using
    End Sub


    'For testing purposes
    Public Sub UpdateCondenser(acc As Accessories) Implements IDatabaseService.UpdateCondenser
        Using context As New AppDbContext()
            'Dim con = context.condensers.FirstOrDefault(Function(x) x.id = condenser.id)
            If acc IsNot Nothing Then
                context.accessories.Attach(acc)
                context.Entry(acc).Property(Function(x) x.condenser_id).IsModified = True
                context.SaveChanges()
            End If
        End Using
    End Sub

    Public Sub SaveCompany(company As Company) Implements IDatabaseService.SaveCompany
        Using context As New AppDbContext()
            context.Add(company)
            context.SaveChanges()
        End Using
    End Sub

    Public Function GetAllCondenser() As List(Of CondenserList) Implements IDatabaseService.GetAllCondenser
        Using context As New AppDbContext()
            Return context.Set(Of CondenserList)().ToList()
        End Using
    End Function

    Public Function GetAllCompany() As List(Of Company) Implements IDatabaseService.GetAllCompany
        Using context As New AppDbContext()
            Return context.Set(Of Company)().ToList()
        End Using
    End Function

    Public Function GetCondenserById(Of T As Class)(id As Integer) As T Implements IDatabaseService.GetCondenserById
        Throw New NotImplementedException()
    End Function

    Public Function GetCompanyById(Of T As Class)(id As Integer) As T Implements IDatabaseService.GetCompanyById
        Throw New NotImplementedException()
    End Function




    'Public Sub SaveCompany(company As Company) Implements IDatabaseService.SaveCompany
    '    Throw New NotImplementedException()
    'End Sub

    'Private Sub IDatabaseService_UpdateCompany(company As Company) Implements IDatabaseService.UpdateCompany
    '    UpdateCompany(company)
    'End Sub

    'Public Function GetAllCondenser(Of T As Class)() As List(Of T) Implements IDatabaseService.GetAllCondenser
    '    Using context As New AppDbContext()
    '        Return context.Set(Of T)().ToList()
    '    End Using
    'End Function

    'Public Function GetCondenserById(Of T As Class)(id As Integer) As T Implements IDatabaseService.GetCondenserById
    '    Using context As New AppDbContext()
    '        Return context.Set(Of T)().Find(id)
    '    End Using
    'End Function

    'Public Function GetCompanyId(Of T As Class)(id As Integer) As T Implements IDatabaseService.GetCustomerById
    '    Throw New NotImplementedException()
    'End Function

    'Public Function GetAllCustomer(Of T As Class)() As List(Of T) Implements IDatabaseService.GetAllCustomer
    '    Using context As New AppDbContext()
    '        Return context.Set(Of T)().ToList()
    '    End Using
    'End Function

    'Public Function GetCompanyById(Of T As Class)(id As Integer) As T Implements IDatabaseService.GetCompanyById
    '    Throw New NotImplementedException()
    'End Function
End Class
