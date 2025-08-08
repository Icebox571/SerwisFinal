Imports System.Windows
Imports System.Windows.Controls
Imports Microsoft.EntityFrameworkCore

Namespace SerwisFinal

    Public Class DevicesView

#Region "Logika ładowania danych"
        Private Sub UserControl_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded
            LoadCategories()
        End Sub

        Private Sub LoadCategories()
            Try
                Using db As New AppContext()
                    Dim categories = db.Categories.OrderBy(Function(c) c.Name).ToList()
                    categories.Insert(0, New Category With {.CategoryID = 0, .Name = "Wszystkie kategorie"})
                    lstCategories.ItemsSource = categories
                    lstCategories.SelectedIndex = 0
                End Using
            Catch ex As Exception
                MessageBox.Show("Wystąpił błąd podczas ładowania kategorii urządzeń." & vbCrLf & "Błąd: " & ex.Message, "Błąd Bazy Danych", MessageBoxButton.OK, MessageBoxImage.Error)
            End Try
        End Sub

        Public Sub LoadDeviceModels() ' Zmieniono na Public, aby odświeżać z zewnątrz
            If lstCategories.SelectedItem Is Nothing Then Return
            Dim selectedCategory = CType(lstCategories.SelectedItem, Category)
            Try
                Using db As New AppContext()
                    Dim query = db.DeviceModels.Include(Function(m) m.Manufacturer).AsQueryable()

                    If selectedCategory.CategoryID > 0 Then
                        query = query.Where(Function(m) m.CategoryID = selectedCategory.CategoryID)
                    End If

                    DeviceModelsDataGrid.ItemsSource = query.OrderBy(Function(m) m.Manufacturer.Name).ThenBy(Function(m) m.Name).ToList()
                End Using
            Catch ex As Exception
                MessageBox.Show("Wystąpił błąd podczas ładowania modeli urządzeń." & vbCrLf & "Błąd: " & ex.Message, "Błąd Bazy Danych", MessageBoxButton.OK, MessageBoxImage.Error)
            End Try
        End Sub
#End Region

#Region "Obsługa zdarzeń"
        Private Sub lstCategories_SelectionChanged(sender As Object, e As SelectionChangedEventArgs) Handles lstCategories.SelectionChanged
            LoadDeviceModels()
        End Sub

        ' ############ NOWA LOGIKA TUTAJ ############
        Private Sub btnAddDeviceModel_Click(sender As Object, e As RoutedEventArgs) Handles btnAddDeviceModel.Click
            Dim editWindow As New DeviceModelEditWindow()
            If editWindow.ShowDialog() = True Then
                ' Odśwież listę modeli po dodaniu nowego
                LoadDeviceModels()
            End If
        End Sub

        Private Sub btnEditDeviceModel_Click(sender As Object, e As RoutedEventArgs)
            Dim button = CType(sender, Button)
            Dim modelToEdit = CType(button.DataContext, DeviceModel)
            If modelToEdit Is Nothing Then Return

            Dim editWindow As New DeviceModelEditWindow(modelToEdit.DeviceModelID)
            If editWindow.ShowDialog() = True Then
                LoadDeviceModels()
            End If
        End Sub

        Private Sub btnRefresh_Click(sender As Object, e As RoutedEventArgs) Handles btnRefresh.Click
            ' Po prostu ponownie ładujemy kategorie, co wywoła kaskadowe odświeżenie modeli
            LoadCategories()
        End Sub

        Private Sub btnDeleteDeviceModel_Click(sender As Object, e As RoutedEventArgs)
            Dim button = CType(sender, Button)
            Dim modelToDelete = CType(button.DataContext, DeviceModel)
            If modelToDelete Is Nothing Then Return

            If MessageBox.Show($"Czy na pewno chcesz usunąć model '{modelToDelete.Name}'?", "Potwierdzenie", MessageBoxButton.YesNo, MessageBoxImage.Warning) = MessageBoxResult.No Then
                Return
            End If

            Try
                Using db As New AppContext()
                    ' Sprawdzamy, czy model nie jest używany w żadnym urządzeniu
                    If db.Devices.Any(Function(d) d.DeviceModelID = modelToDelete.DeviceModelID) Then
                        MessageBox.Show("Nie można usunąć tego modelu, ponieważ jest przypisany do co najmniej jednego urządzenia w bazie.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error)
                        Return
                    End If

                    db.DeviceModels.Remove(modelToDelete)
                    db.SaveChanges()
                    LoadDeviceModels()
                End Using
            Catch ex As Exception
                MessageBox.Show("Błąd usuwania modelu: " & ex.Message, "Błąd", MessageBoxButton.OK, MessageBoxImage.Error)
            End Try
        End Sub
#End Region

    End Class

End Namespace