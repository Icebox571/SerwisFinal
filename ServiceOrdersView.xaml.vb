Imports System.Windows
Imports Microsoft.EntityFrameworkCore
Imports System.Windows.Controls
Imports System.Windows.Media

Namespace SerwisFinal
    Public Class ServiceOrdersView

#Region "Zmienne klasowe"
        Private allServiceOrders As List(Of ServiceOrder)
        Private showCompleted As Boolean = False
        Private Const PlaceholderText As String = "Wpisz numer zlecenia lub nazwisko klienta ..."
#End Region

#Region "Zdarzenia Główne"
        Private Sub UserControl_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded
            LoadServiceOrders()
            InitializeSearchBar()
        End Sub
#End Region

#Region "Logika Ładowania Danych"
        Public Sub LoadServiceOrders()
            Try
                Using db As New AppContext()
                    Dim query = db.ServiceOrders _
                        .Include(Function(o) o.Client) _
                        .Include(Function(o) o.Device).ThenInclude(Function(d) d.DeviceModel) _
                        .Include(Function(o) o.Status) _
                        .AsQueryable()

                    If Not showCompleted Then
                        Dim completedStatusNames As New List(Of String) From {"Zakończony", "Anulowany"}
                        query = query.Where(Function(o) Not completedStatusNames.Contains(o.Status.Name))
                    End If

                    allServiceOrders = query.OrderByDescending(Function(o) o.DateCreated).ToList()
                    ApplyFilter()
                End Using
            Catch ex As Exception
                MessageBox.Show("Wystąpił błąd podczas ładowania zleceň." & vbCrLf & "Błąd: " & ex.Message, "Błąd Bazy Danych", MessageBoxButton.OK, MessageBoxImage.Error)
            End Try
        End Sub
#End Region

#Region "Logika wyszukiwania i filtrowania"
        Private Sub txtSearch_TextChanged(sender As Object, e As TextChangedEventArgs) Handles txtSearch.TextChanged
            ApplyFilter()
        End Sub

        Private Sub ApplyFilter()
            If allServiceOrders Is Nothing Then Return

            Dim searchText As String
            If txtSearch.Text = PlaceholderText Then
                searchText = ""
            Else
                searchText = txtSearch.Text.Trim().ToLower()
            End If

            If String.IsNullOrWhiteSpace(searchText) Then
                OrdersDataGrid.ItemsSource = allServiceOrders
                Return
            End If

            Dim filteredList = allServiceOrders.Where(Function(order)
                                                          Return order.OrderID.ToString().Contains(searchText) OrElse
                                                                 (order.Client IsNot Nothing AndAlso order.Client.FullName.ToLower().Contains(searchText)) OrElse
                                                                 (order.Device IsNot Nothing AndAlso order.Device.DeviceModel IsNot Nothing AndAlso order.Device.DeviceModel.Name.ToLower().Contains(searchText))
                                                      End Function).ToList()
            OrdersDataGrid.ItemsSource = filteredList
        End Sub
#End Region

#Region "Obsługa zdarzeń przycisków"
        Private Sub btnRefreshOrders_Click(sender As Object, e As RoutedEventArgs) Handles btnRefreshOrders.Click
            LoadServiceOrders()
        End Sub

        Private Sub btnAddOrder_Click(sender As Object, e As RoutedEventArgs) Handles btnAddOrder.Click
            Dim editWindow As New ServiceOrderEditWindow()
            If editWindow.ShowDialog() = True Then
                LoadServiceOrders()
            End If
        End Sub

        Private Sub btnEditOrder_Click(sender As Object, e As RoutedEventArgs)
            Dim button = CType(sender, Button)
            Dim orderToEdit = CType(button.DataContext, ServiceOrder)
            If orderToEdit Is Nothing Then Return

            Dim editWindow As New ServiceOrderEditWindow(orderToEdit.OrderID)
            If editWindow.ShowDialog() = True Then
                LoadServiceOrders()
            End If
        End Sub

        Private Sub btnDeleteOrder_Click(sender As Object, e As RoutedEventArgs)
            Dim button = CType(sender, Button)
            Dim orderToDelete = CType(button.DataContext, ServiceOrder)
            If orderToDelete Is Nothing Then Return

            If MessageBox.Show($"Czy na pewno chcesz usunąć zlecenie nr {orderToDelete.OrderID}?", "Potwierdzenie", MessageBoxButton.YesNo, MessageBoxImage.Warning) = MessageBoxResult.No Then
                Return
            End If

            Try
                Using db As New AppContext()
                    db.ServiceOrders.Remove(orderToDelete)
                    db.SaveChanges()
                    LoadServiceOrders()
                End Using
            Catch ex As Exception
                MessageBox.Show("Błąd usuwania zlecenia: " & ex.Message, "Błąd", MessageBoxButton.OK, MessageBoxImage.Error)
            End Try
        End Sub

        Private Sub btnToggleCompleted_Click(sender As Object, e As RoutedEventArgs) Handles btnHideCompleted.Click, btnShowCompleted.Click
            showCompleted = Not showCompleted

            If showCompleted Then
                btnShowCompleted.Visibility = Visibility.Collapsed
                btnHideCompleted.Visibility = Visibility.Visible
            Else
                btnShowCompleted.Visibility = Visibility.Visible
                btnHideCompleted.Visibility = Visibility.Collapsed
            End If

            LoadServiceOrders()
        End Sub
#End Region

#Region "Logika Placeholdera Pola Wyszukiwania"
        Private Sub InitializeSearchBar()
            txtSearch.Text = PlaceholderText
            txtSearch.Foreground = Brushes.Gray
        End Sub

        Private Sub txtSearch_GotFocus(sender As Object, e As RoutedEventArgs) Handles txtSearch.GotFocus
            If txtSearch.Text = PlaceholderText Then
                txtSearch.Text = ""
                txtSearch.Foreground = Brushes.White
            End If
        End Sub

        Private Sub txtSearch_LostFocus(sender As Object, e As RoutedEventArgs) Handles txtSearch.LostFocus
            If String.IsNullOrWhiteSpace(txtSearch.Text) Then
                InitializeSearchBar()
            End If
        End Sub
#End Region

    End Class
End Namespace