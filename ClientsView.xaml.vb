Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Media
Imports Microsoft.EntityFrameworkCore

Namespace SerwisFinal
    Public Class ClientsView

#Region "Zmienne i stałe klasowe"
        Private Const PlaceholderText As String = "Wpisz frazę do wyszukania..."
        Private allClients As List(Of Client)
#End Region

#Region "Główne zdarzenia widoku"
        Private Sub UserControl_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded
            LoadClientsFromDatabase()
            InitializeSearchBar()
            ClientsDataGrid.CanUserResizeColumns = False
        End Sub
#End Region

#Region "Logika operacji na bazie danych (CRUD)"
        Public Sub LoadClientsFromDatabase()
            Try
                Using db As New AppContext()
                    allClients = db.Clients.Include(Function(c) c.Devices).OrderBy(Function(c) c.LastName).ThenBy(Function(c) c.FirstName).ToList()
                    ApplyFilter()
                End Using
            Catch ex As Exception
                MessageBox.Show("Wystąpił błąd podczas ładowania danych klientów." & vbCrLf & "Błąd: " & ex.Message, "Błąd Bazy Danych", MessageBoxButton.OK, MessageBoxImage.Error)
            End Try
        End Sub
#End Region

#Region "Obsługa zdarzeń przycisków i kontrolek"
        Private Sub btnRefresh_Click(sender As Object, e As RoutedEventArgs) Handles btnRefresh.Click
            LoadClientsFromDatabase()
        End Sub

        Private Sub btnAddClient_Click(sender As Object, e As RoutedEventArgs) Handles btnAddClient.Click
            ' 1. Tworzymy nowe okno w trybie dodawania (używając konstruktora bez parametrów).
            Dim editWindow As New ClientEditWindow()

            ' 2. Otwieramy okno jako modalne (ShowDialog).
            '    Kod w tym miejscu zatrzyma się, dopóki okno edycji nie zostanie zamknięte.
            Dim result As Boolean? = editWindow.ShowDialog()

            ' 3. Sprawdzamy, czy użytkownik zapisał zmiany.
            '    ClientEditWindow ustawia DialogResult na True po udanym zapisie.
            If result.HasValue AndAlso result.Value = True Then
                ' 4. Jeśli tak, odświeżamy listę, aby zobaczyć nowego klienta.
                LoadClientsFromDatabase()
            End If
        End Sub

        Private Sub btnEditClient_Click(sender As Object, e As RoutedEventArgs)
            ' 1. Pobieramy przycisk, który został kliknięty.
            Dim button = CType(sender, Button)

            ' 2. Pobieramy obiekt danych dla wiersza, w którym znajduje się przycisk.
            '    DataContext w tym kontekście to obiekt typu 'Client' dla danego wiersza.
            Dim clientToEdit = CType(button.DataContext, Client)

            ' 3. Sprawdzamy, czy udało się pobrać klienta (zabezpieczenie).
            If clientToEdit Is Nothing Then
                MessageBox.Show("Nie można zidentyfikować klienta do edycji.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning)
                Return
            End If

            ' 4. Tworzymy okno edycji w trybie EDYCJI, przekazując ID klienta do konstruktora.
            Dim editWindow As New ClientEditWindow(clientToEdit.ClientID)

            ' 5. Otwieramy okno modalnie i czekamy na jego zamknięcie.
            Dim result As Boolean? = editWindow.ShowDialog()

            ' 6. Jeśli okno zwróciło 'True' (czyli zmiany zostały zapisane), odświeżamy listę.
            If result.HasValue AndAlso result.Value = True Then
                LoadClientsFromDatabase()
            End If
        End Sub

        Private Sub btnDeleteClient_Click(sender As Object, e As RoutedEventArgs)
            ' 1. Pobieramy przycisk i obiekt klienta, tak jak przy edycji.
            Dim button = CType(sender, Button)
            Dim clientToDelete = CType(button.DataContext, Client)

            If clientToDelete Is Nothing Then
                MessageBox.Show("Nie można zidentyfikować klienta do usunięcia.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning)
                Return
            End If

            ' 2. Pytamy użytkownika o potwierdzenie. To ważny krok, aby uniknąć przypadkowego usunięcia.
            Dim confirmationResult = MessageBox.Show($"Czy na pewno chcesz usunąć klienta '{clientToDelete.FullName}'?" & vbCrLf & vbCrLf & "UWAGA: Wszystkie urządzenia i zlecenia serwisowe powiązane z tym klientem również zostaną usunięte!", "Potwierdzenie usunięcia", MessageBoxButton.YesNo, MessageBoxImage.Warning)

            If confirmationResult = MessageBoxResult.No Then
                ' Użytkownik anulował operację.
                Return
            End If

            ' 3. Użytkownik potwierdził, przechodzimy do usuwania.
            Try
                Using db As New AppContext()
                    ' Pobieramy klienta z bazy danych wraz z jego powiązanymi zleceniami i urządzeniami.
                    ' To ważne, aby EF Core wiedział, co ma usunąć kaskadowo.
                    Dim clientWithRelatedData = db.Clients _
                        .Include(Function(c) c.ServiceOrders) _
                        .Include(Function(c) c.Devices) _
                        .SingleOrDefault(Function(c) c.ClientID = clientToDelete.ClientID)

                    If clientWithRelatedData IsNot Nothing Then
                        ' Usuwamy klienta. Entity Framework domyślnie zajmie się usunięciem
                        ' powiązanych encji (ServiceOrders, Devices), jeśli klucze obce są
                        ' poprawnie skonfigurowane (a są).
                        db.Clients.Remove(clientWithRelatedData)
                        db.SaveChanges()

                        ' Informujemy użytkownika o sukcesie.
                        MessageBox.Show("Klient i jego powiązane dane zostały pomyślnie usunięte.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information)

                        ' Odświeżamy listę, aby usunięty klient zniknął.
                        LoadClientsFromDatabase()
                    Else
                        MessageBox.Show("Nie znaleziono klienta w bazie danych. Mógł zostać usunięty przez innego użytkownika.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error)
                    End If
                End Using
            Catch ex As Exception
                ' Obsługa błędów, np. problemów z połączeniem z bazą.
                MessageBox.Show("Wystąpił błąd podczas usuwania klienta." & vbCrLf & "Błąd: " & ex.Message, "Błąd Bazy Danych", MessageBoxButton.OK, MessageBoxImage.Error)
            End Try
        End Sub


        Private Sub btnUnlockColumns_Click(sender As Object, e As RoutedEventArgs) Handles btnUnlockColumns.Click
            ClientsDataGrid.CanUserResizeColumns = True
            btnUnlockColumns.Visibility = Visibility.Collapsed
            btnLockColumns.Visibility = Visibility.Visible
        End Sub

        Private Sub btnLockColumns_Click(sender As Object, e As RoutedEventArgs) Handles btnLockColumns.Click
            ClientsDataGrid.CanUserResizeColumns = False
            btnLockColumns.Visibility = Visibility.Collapsed
            btnUnlockColumns.Visibility = Visibility.Visible
        End Sub
#End Region

#Region "Logika pola wyszukiwania"
        Private Sub InitializeSearchBar()
            txtSearch.Text = PlaceholderText
            txtSearch.Foreground = New SolidColorBrush(CType(ColorConverter.ConvertFromString("#94a3b8"), Color))
        End Sub

        Private Sub txtSearch_TextChanged(sender As Object, e As TextChangedEventArgs) Handles txtSearch.TextChanged
            ApplyFilter()
        End Sub

        Private Sub ApplyFilter()
            If allClients Is Nothing Then Return
            Dim searchText = txtSearch.Text.Trim().ToLower()
            If String.IsNullOrWhiteSpace(searchText) OrElse searchText = PlaceholderText.ToLower() Then
                ClientsDataGrid.ItemsSource = allClients
                Return
            End If
            Dim filteredList As New List(Of Client)
            For Each client As Client In allClients
                Dim isMatch As Boolean = False
                If client.FullName.ToLower().Contains(searchText) Then isMatch = True
                If Not isMatch AndAlso client.Email IsNot Nothing AndAlso client.Email.ToLower().Contains(searchText) Then isMatch = True
                If Not isMatch AndAlso client.Phone IsNot Nothing AndAlso client.Phone.Contains(searchText) Then isMatch = True
                If Not isMatch AndAlso client.Address IsNot Nothing AndAlso client.Address.ToLower().Contains(searchText) Then isMatch = True
                If Not isMatch AndAlso client.ClientID.ToString().Contains(searchText) Then isMatch = True
                If isMatch Then
                    filteredList.Add(client)
                End If
            Next
            ClientsDataGrid.ItemsSource = filteredList
        End Sub

        Private Sub txtSearch_GotFocus(sender As Object, e As RoutedEventArgs) Handles txtSearch.GotFocus
            If txtSearch.Text = PlaceholderText Then
                txtSearch.Text = ""
                txtSearch.Foreground = New SolidColorBrush(Colors.White)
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