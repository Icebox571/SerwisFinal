Imports System.Collections.ObjectModel
Imports System.Windows
Imports System.Windows.Input
Imports Microsoft.EntityFrameworkCore

Namespace SerwisFinal

    Public Class ClientEditWindow

#Region "Zmienne i właściwości"
        Private isEditMode As Boolean = False
        Private editingClient As Client
        Private devicesInForm As ObservableCollection(Of Device)
#End Region

#Region "Konstruktory i zdarzenia okna"
        ' Konstruktor dla trybu DODAWANIA (wywoływany przez "Dodaj Klienta")
        Public Sub New()
            InitializeComponent()
            isEditMode = False
            editingClient = New Client()
            devicesInForm = New ObservableCollection(Of Device)()
        End Sub

        ' Konstruktor dla trybu EDYCJI (wywoływany przez "Edytuj")
        Public Sub New(clientID As Integer)
            InitializeComponent()
            isEditMode = True
            LoadClientData(clientID)
        End Sub

        ' Metoda wywoływana po załadowaniu okna.
        Private Sub ClientEditWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded
            SetupWindow()
        End Sub

        ' Metoda do ładowania danych klienta w trybie edycji
        Private Sub LoadClientData(clientID As Integer)
            Using db As New AppContext()
                editingClient = db.Clients.Include(Function(c) c.Devices) _
                                .ThenInclude(Function(d) d.DeviceModel) _
                                .ThenInclude(Function(dm) dm.Category) _
                                .Include(Function(c) c.Devices) _
                                .ThenInclude(Function(d) d.DeviceModel) _
                                .ThenInclude(Function(dm) dm.Manufacturer) _
                                .SingleOrDefault(Function(c) c.ClientID = clientID)
            End Using

            If editingClient IsNot Nothing Then
                devicesInForm = New ObservableCollection(Of Device)(editingClient.Devices)
            Else
                MessageBox.Show("Nie znaleziono klienta o podanym ID.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error)
                Me.Close()
            End If
        End Sub

        ' Ustawia odpowiednie etykiety i dane w formularzu
        Private Sub SetupWindow()
            If isEditMode Then
                lblClientFormTitle.Text = "Edytuj dane klienta"
                btnSaveClient.Content = "Zapisz zmiany"
                lblClientIDBlock.Visibility = Visibility.Visible
                lblClientID.Text = editingClient.ClientID.ToString()
                ' Wypełniamy pola
                txtFullName.Text = editingClient.FullName
                txtEmail.Text = editingClient.Email
                txtPhone.Text = editingClient.Phone
                txtAddress.Text = editingClient.Address
            Else
                lblClientFormTitle.Text = "Dodaj nowego klienta"
                btnSaveClient.Content = "Dodaj klienta"
            End If
            ' Ustawiamy źródło danych dla listy urządzeń
            icDevicesList.ItemsSource = devicesInForm
            UpdateDevicePlaceholderVisibility()
        End Sub

        Private Sub Window_MouseDown(sender As Object, e As MouseButtonEventArgs)
            If e.LeftButton = MouseButtonState.Pressed Then
                DragMove()
            End If
        End Sub
#End Region

#Region "Logika przycisków i zdarzeń"
        Private Sub btnSaveClient_Click(sender As Object, e As RoutedEventArgs) Handles btnSaveClient.Click
            ' Walidacja
            If String.IsNullOrWhiteSpace(txtFullName.Text) OrElse String.IsNullOrWhiteSpace(txtEmail.Text) Then
                MessageBox.Show("Pola 'Imię i nazwisko' oraz 'Email' są wymagane.", "Błąd Walidacji", MessageBoxButton.OK, MessageBoxImage.Warning)
                Return
            End If

            ' Dzielimy imię i nazwisko
            Dim fullNameParts As List(Of String) = txtFullName.Text.Trim().Split(" "c, StringSplitOptions.RemoveEmptyEntries).ToList()
            Dim firstName As String = ""
            Dim lastName As String = ""
            If fullNameParts.Count > 0 Then
                firstName = fullNameParts(0)
                If fullNameParts.Count > 1 Then
                    lastName = String.Join(" ", fullNameParts.Skip(1))
                End If
            End If

            ' Aktualizujemy dane obiektu
            editingClient.FirstName = firstName
            editingClient.LastName = lastName
            editingClient.Email = txtEmail.Text.Trim()
            editingClient.Phone = txtPhone.Text.Trim()
            editingClient.Address = txtAddress.Text.Trim()

            ' Zapis do bazy
            Using db As New AppContext()
                If isEditMode Then
                    db.Clients.Update(editingClient)
                Else
                    db.Clients.Add(editingClient)
                End If
                db.SaveChanges()
            End Using

            Me.DialogResult = True
            Me.Close()
        End Sub

        Private Sub btnClose_Click(sender As Object, e As RoutedEventArgs) Handles btnClose.Click, btnCancel.Click
            Me.DialogResult = False
            Me.Close()
        End Sub

        ' Na razie przyciski urządzeń są nieaktywne
        Private Sub btnOpenAddDeviceForm_Click(sender As Object, e As RoutedEventArgs) Handles btnOpenAddDeviceForm.Click
            MessageBox.Show("Funkcjonalność dodawania urządzeń zostanie zaimplementowana wkrótce.")
        End Sub

        Private Sub btnDeleteDeviceFromList_Click(sender As Object, e As RoutedEventArgs)
        End Sub
#End Region

#Region "Metody pomocnicze"
        ' Pokazuje lub ukrywa tekst "Ten klient nie ma..."
        Private Sub UpdateDevicePlaceholderVisibility()
            If devicesInForm IsNot Nothing AndAlso devicesInForm.Any() Then
                tbDevicePlaceholder.Visibility = Visibility.Collapsed
            Else
                tbDevicePlaceholder.Visibility = Visibility.Visible
            End If
        End Sub
#End Region

    End Class

End Namespace