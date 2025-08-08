Imports Microsoft.EntityFrameworkCore
Imports System
Imports System.Collections.Generic
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Public Class Client
    <Key> Public Property ClientID As Integer
    Public Property FirstName As String = String.Empty
    Public Property LastName As String = String.Empty
    Public Property CompanyName As String
    Public Property Address As String
    Public Property Phone As String
    Public Property Email As String = String.Empty
    Public Property NIP As String
    Public Property REGON As String
    Public Overridable Property Devices As ICollection(Of Device) = New List(Of Device)()
    Public Overridable Property ServiceOrders As ICollection(Of ServiceOrder) = New List(Of ServiceOrder)()
    <NotMapped> Public ReadOnly Property FullName As String
        Get
            Return $"{FirstName} {LastName}"
        End Get
    End Property
End Class

Public Class Device
    <Key> Public Property DeviceID As Integer
    Public Property ManufacturerCode As String
    Public Property Notes As String
    Public Property DeviceModelID As Integer
    <ForeignKey("DeviceModelID")> Public Overridable Property DeviceModel As DeviceModel
    Public Property ClientID As Integer
    <ForeignKey("ClientID")> Public Overridable Property Client As Client
    Public Overridable Property ServiceOrders As ICollection(Of ServiceOrder) = New List(Of ServiceOrder)()

    ' Dodajemy właściwość NotMapped do wyświetlania w ComboBox
    <NotMapped> Public ReadOnly Property DisplayName As String
        Get
            If DeviceModel IsNot Nothing Then
                Return $"{DeviceModel.Name} (SN: {If(String.IsNullOrWhiteSpace(ManufacturerCode), "brak", ManufacturerCode)})"
            Else
                Return "Nieznane urządzenie"
            End If
        End Get
    End Property
End Class

Public Class Category
    <Key> Public Property CategoryID As Integer
    Public Property Name As String = String.Empty
    Public Overridable Property DeviceModels As ICollection(Of DeviceModel) = New List(Of DeviceModel)()
End Class

Public Class Manufacturer
    <Key> Public Property ManufacturerID As Integer
    Public Property Name As String = String.Empty
    Public Overridable Property DeviceModels As ICollection(Of DeviceModel) = New List(Of DeviceModel)()
End Class

Public Class DeviceModel
    <Key> Public Property DeviceModelID As Integer
    Public Property Name As String = String.Empty
    Public Property CategoryID As Integer
    <ForeignKey("CategoryID")> Public Overridable Property Category As Category
    Public Property ManufacturerID As Integer
    <ForeignKey("ManufacturerID")> Public Overridable Property Manufacturer As Manufacturer
End Class

Public Class OrderStatus
    <Key> Public Property StatusID As Integer
    Public Property Name As String = String.Empty
    Public Property IconPath As String = String.Empty
    Public Overridable Property ServiceOrders As ICollection(Of ServiceOrder) = New List(Of ServiceOrder)()
End Class

Public Class Priority
    <Key> Public Property PriorityID As Integer
    Public Property Name As String = String.Empty
    Public Overridable Property ServiceOrders As ICollection(Of ServiceOrder) = New List(Of ServiceOrder)()
End Class

Public Class Technician
    <Key> Public Property TechnicianID As Integer
    Public Property Name As String = String.Empty
    Public Overridable Property ServiceOrders As ICollection(Of ServiceOrder) = New List(Of ServiceOrder)()
End Class


Public Class ServiceOrder
    <Key> Public Property OrderID As Integer
    Public Property DateCreated As DateTime
    Public Property DateFinished As DateTime?
    Public Property ProblemDescription As String = String.Empty
    Public Property AdminNotes As String
    Public Property ClientID As Integer
    <ForeignKey("ClientID")> Public Overridable Property Client As Client
    Public Property DeviceID As Integer
    <ForeignKey("DeviceID")> Public Overridable Property Device As Device
    Public Property StatusID As Integer
    <ForeignKey("StatusID")> Public Overridable Property Status As OrderStatus

    Public Property PriorityID As Integer
    <ForeignKey("PriorityID")> Public Overridable Property Priority As Priority
    Public Property TechnicianID As Integer? ' Nullable, bo może być nieprzypisany
    <ForeignKey("TechnicianID")> Public Overridable Property Technician As Technician
    Public Property Cost As Decimal?
    Public Property MaxCost As Decimal?
    Public Property EstimatedCompletionDate As DateTime?
    Public Property ClientProvidedInfo As String ' Będziemy tu przechowywać dane jako JSON
End Class



Public Class AppContext
    Inherits DbContext

    Public Property Clients As DbSet(Of Client)
    Public Property Devices As DbSet(Of Device)
    Public Property Categories As DbSet(Of Category)
    Public Property Manufacturers As DbSet(Of Manufacturer)
    Public Property DeviceModels As DbSet(Of DeviceModel)
    Public Property ServiceOrders As DbSet(Of ServiceOrder)
    Public Property OrderStatuses As DbSet(Of OrderStatus)

    ' ############ BRAKUJĄCY KOD ZOSTAŁ DODANY TUTAJ ############
    Public Property Priorities As DbSet(Of Priority)
    Public Property Technicians As DbSet(Of Technician)


    Protected Overrides Sub OnConfiguring(optionsBuilder As DbContextOptionsBuilder)
        If Not optionsBuilder.IsConfigured Then
            optionsBuilder.UseSqlite("Data Source=service.db")
        End If
    End Sub
End Class