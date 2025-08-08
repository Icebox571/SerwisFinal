Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input
Imports Microsoft.EntityFrameworkCore

Namespace SerwisFinal
    Public Class DeviceModelSelectionWindow

#Region "Zmienne i właściwości"
        Public SelectedModel As DeviceModel
        Private allModels As List(Of DeviceModel)
#End Region

#Region "Zdarzenia Okna"
        Private Sub Window_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded
            LoadCategories()
        End Sub

        Private Sub Window_MouseDown(sender As Object, e As MouseButtonEventArgs)
            If e.LeftButton = MouseButtonState.Pressed Then
                DragMove()
            End If
        End Sub

        Private Sub btnClose_Click(sender As Object, e As RoutedEventArgs)
            Me.DialogResult = False
            Me.Close()
        End Sub
#End Region

#Region "Logika Danych i Filtrowania"
        Private Sub LoadCategories()
            Try
                Using db As New AppContext()
                    Dim categories = db.Categories.OrderBy(Function(c) c.Name).ToList()
                    categories.Insert(0, New Category With {.CategoryID = 0, .Name = "Wszystkie kategorie"})
                    lstCategories.ItemsSource = categories
                    lstCategories.DisplayMemberPath = "Name"
                    lstCategories.SelectedIndex = 0
                End Using
            Catch ex As Exception
                MessageBox.Show("Błąd ładowania kategorii: " & ex.Message)
            End Try
        End Sub

        Private Sub LoadDeviceModels()
            If lstCategories.SelectedItem Is Nothing Then Return
            Dim selectedCategory = CType(lstCategories.SelectedItem, Category)
            Try
                Using db As New AppContext()
                    Dim query = db.DeviceModels.Include(Function(m) m.Manufacturer).AsQueryable()
                    If selectedCategory.CategoryID > 0 Then
                        query = query.Where(Function(m) m.CategoryID = selectedCategory.CategoryID)
                    End If
                    allModels = query.OrderBy(Function(m) m.Manufacturer.Name).ThenBy(Function(m) m.Name).ToList()
                    ApplyFilter()
                End Using
            Catch ex As Exception
                MessageBox.Show("Błąd ładowania modeli: " & ex.Message)
            End Try
        End Sub

        Private Sub lstCategories_SelectionChanged(sender As Object, e As SelectionChangedEventArgs)
            LoadDeviceModels()
        End Sub

        Private Sub txtSearch_TextChanged(sender As Object, e As TextChangedEventArgs)
            ApplyFilter()
        End Sub

        Private Sub ApplyFilter()
            If allModels Is Nothing Then Return
            Dim searchText = txtSearch.Text.Trim().ToLower()
            If String.IsNullOrWhiteSpace(searchText) Then
                DeviceModelsListView.ItemsSource = allModels
                Return
            End If
            Dim filteredList = allModels.Where(Function(m) m.Name.ToLower().Contains(searchText) OrElse
                                                               (m.Manufacturer IsNot Nothing AndAlso m.Manufacturer.Name.ToLower().Contains(searchText))).ToList()
            DeviceModelsListView.ItemsSource = filteredList
        End Sub
#End Region

#Region "Logika Wyboru"
        Private Sub btnSelect_Click(sender As Object, e As RoutedEventArgs)
            SelectAndClose()
        End Sub

        Private Sub DeviceModelsListView_MouseDoubleClick(sender As Object, e As MouseButtonEventArgs)
            SelectAndClose()
        End Sub

        Private Sub SelectAndClose()
            If DeviceModelsListView.SelectedItem IsNot Nothing Then
                SelectedModel = CType(DeviceModelsListView.SelectedItem, DeviceModel)
                Me.DialogResult = True
                Me.Close()
            Else
                MessageBox.Show("Proszę wybrać model z listy.", "Brak wyboru", MessageBoxButton.OK, MessageBoxImage.Warning)
            End If
        End Sub
#End Region

    End Class
End Namespace