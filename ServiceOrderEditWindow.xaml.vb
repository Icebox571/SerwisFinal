Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input
Imports Microsoft.EntityFrameworkCore

Namespace SerwisFinal
    Public Class ServiceOrderEditWindow

#Region "Zmienne klasowe"
        Private isEditMode As Boolean = False
        Private editingOrder As ServiceOrder
        Private isWindowLoaded As Boolean = False
        Private selectedClient As Client
        Private selectedDeviceModel As DeviceModel
        Private selectedDevice As Device ' Potrzebne do trybu edycji
#End Region

#Region "Konstruktory i zdarzenia okna"
        Public Sub New()
            InitializeComponent()
            isEditMode = False
            editingOrder = New ServiceOrder()
        End Sub

        Public Sub New(orderID As Integer)
            InitializeComponent()
            isEditMode = True
            LoadOrderData(orderID)
        End Sub

        Private Sub Window_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded
            LoadComboBoxData()
            SetupWindow()
            isWindowLoaded = True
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

#Region "Logika Ładowania Danych"
        Private Sub LoadComboBoxData()
            Try
                Using db As New AppContext()
                    cmbStatus.ItemsSource = db.OrderStatuses.ToList()
                    cmbStatus.DisplayMemberPath = "Name"
                    cmbStatus.SelectedValuePath = "StatusID"

                    cmbPriority.ItemsSource = db.Priorities.ToList()
                    cmbPriority.DisplayMemberPath = "Name"
                    cmbPriority.SelectedValuePath = "PriorityID"

                    cmbTechnician.ItemsSource = db.Technicians.ToList()
                    cmbTechnician.DisplayMemberPath = "Name"
                    cmbTechnician.SelectedValuePath = "TechnicianID"
                End Using
            Catch ex As Exception
                MessageBox.Show("Wystąpił błąd podczas ładowania danych słownikowych." & vbCrLf & "Błąd: " & ex.Message, "Błąd Bazy Danych", MessageBoxButton.OK, MessageBoxImage.Error)
            End Try
        End Sub

        Private Sub LoadOrderData(orderID As Integer)
            Try
                Using db As New AppContext()
                    editingOrder = db.ServiceOrders _
                        .Include(Function(o) o.Client) _
                        .Include(Function(o) o.Device).ThenInclude(Function(d) d.DeviceModel) _
                        .SingleOrDefault(Function(o) o.OrderID = orderID)
                End Using

                If editingOrder Is Nothing Then
                    MessageBox.Show("Nie znaleziono zlecenia o podanym ID.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error)
                    Me.Close()
                    Return
                End If
            Catch ex As Exception
                MessageBox.Show("Błąd ładowania danych zlecenia: " & ex.Message, "Błąd", MessageBoxButton.OK, MessageBoxImage.Error)
                Me.Close()
                Return
            End Try
        End Sub

        Private Sub SetupWindow()
            If isEditMode Then
                lblWindowTitle.Text = "Edytuj zlecenie serwisowe"
                btnSave.Content = "Zapisz zmiany"

                txtOrderNumber.Text = editingOrder.OrderID.ToString()

                selectedClient = editingOrder.Client
                txtSelectedClient.Text = $"{selectedClient.FullName} ({selectedClient.Email})"
                lblSelectedClientID.Text = $"(ID Klienta: {selectedClient.ClientID})"
                lblSelectedClientID.Visibility = Visibility.Visible

                selectedDevice = editingOrder.Device
                txtSelectedDeviceModel.Text = selectedDevice.DeviceModel.Name
                txtManufacturerCode.Text = selectedDevice.ManufacturerCode

                btnSelectClient.IsEnabled = False
                btnAddNewClient.IsEnabled = False
                btnSelectDeviceModel.IsEnabled = False
                btnAddNewDeviceModel.IsEnabled = False
                txtManufacturerCode.IsEnabled = False

                txtProblemDescription.Text = editingOrder.ProblemDescription
                txtNotes.Text = editingOrder.AdminNotes
                txtCost.Text = editingOrder.Cost?.ToString("F2")
                txtMaxCost.Text = editingOrder.MaxCost?.ToString("F2")

                cmbStatus.SelectedValue = editingOrder.StatusID
                cmbPriority.SelectedValue = editingOrder.PriorityID
                cmbTechnician.SelectedValue = editingOrder.TechnicianID

                dpDateCreated.SelectedDate = editingOrder.DateCreated
                dpDateCreated.IsEnabled = False
                dpDateEstimated.SelectedDate = editingOrder.EstimatedCompletionDate
                dpDateFinished.SelectedDate = editingOrder.DateFinished
            Else
                lblWindowTitle.Text = "Dodaj nowe zlecenie serwisowe"
                btnSave.Content = "Dodaj zlecenie"
                dpDateCreated.SelectedDate = DateTime.Now
                dpDateCreated.IsEnabled = False
                dpDateEstimated.SelectedDate = DateTime.Now.AddDays(7)
                cmbStatus.SelectedValue = 1
                cmbTechnician.SelectedValue = 1
                GenerateNextOrderNumber()
            End If
        End Sub

        Private Sub GenerateNextOrderNumber()
            Try
                Using db As New AppContext()
                    If db.ServiceOrders.Any() Then
                        Dim lastOrderId = db.ServiceOrders.Max(Function(o) o.OrderID)
                        txtOrderNumber.Text = (lastOrderId + 1).ToString()
                    Else
                        txtOrderNumber.Text = "1"
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Nie udało się wygenerować numeru zlecenia." & vbCrLf & "Błąd: " & ex.Message, "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning)
                txtOrderNumber.Text = "Błąd"
            End Try
        End Sub
#End Region

#Region "Logika interakcji z formularzem"
        Private Sub btnSelectClient_Click(sender As Object, e As RoutedEventArgs) Handles btnSelectClient.Click
            Dim selectionWindow As New ClientSelectionWindow()
            If selectionWindow.ShowDialog() = True Then
                selectedClient = selectionWindow.SelectedClient
                txtSelectedClient.Text = $"{selectedClient.FullName} ({selectedClient.Email})"
                lblSelectedClientID.Text = $"(ID Klienta: {selectedClient.ClientID})"
                lblSelectedClientID.Visibility = Visibility.Visible
                selectedDeviceModel = Nothing
                txtSelectedDeviceModel.Text = "Nie wybrano modelu..."
            End If
        End Sub

        Private Sub btnAddNewClient_Click(sender As Object, e As RoutedEventArgs) Handles btnAddNewClient.Click
            Dim clientEditWindow As New ClientEditWindow()
            If clientEditWindow.ShowDialog() = True Then
                MessageBox.Show("Nowy klient dodany. Proszę go teraz wybrać z listy.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Information)
            End If
        End Sub

        Private Sub btnSelectDeviceModel_Click(sender As Object, e As RoutedEventArgs) Handles btnSelectDeviceModel.Click
            Dim selectionWindow As New DeviceModelSelectionWindow()
            If selectionWindow.ShowDialog() = True Then
                selectedDeviceModel = selectionWindow.SelectedModel
                txtSelectedDeviceModel.Text = selectedDeviceModel.Name
            End If
        End Sub

        Private Sub btnAddNewDeviceModel_Click(sender As Object, e As RoutedEventArgs) Handles btnAddNewDeviceModel.Click
            Dim editWindow As New DeviceModelEditWindow()
            editWindow.ShowDialog()
        End Sub

        Private Sub txtProblemDescription_TextChanged(sender As Object, e As TextChangedEventArgs) Handles txtProblemDescription.TextChanged
            If Not isWindowLoaded OrElse isEditMode Then Return
            AnalyzeProblemDescription()
        End Sub

        Private Sub AnalyzeProblemDescription()
            Dim description = txtProblemDescription.Text.ToLower()
            Dim rules = {
                New With {Key .Keywords = {"zalany", "zalanie", "woda", "ciecz", "kawa", "piwo", "sok", "wilgoć"}, .PriorityID = 4, .Days = 10, .EstimatedCost = 400},
                New With {Key .Keywords = {"nie włącza się", "brak reakcji", "martwy", "zwarcie", "spalony", "dym", "zapach spalenizny"}, .PriorityID = 3, .Days = 5, .EstimatedCost = 250},
                New With {Key .Keywords = {"brak obrazu", "czarny ekran", "nie wyświetla", "artefakty", "paski na ekranie", "krzaczki", "uszkodzona grafika"}, .PriorityID = 3, .Days = 6, .EstimatedCost = 300},
                New With {Key .Keywords = {"nie ładuje", "problem z ładowaniem", "uszkodzone gniazdo", "wyłamane gniazdo"}, .PriorityID = 2, .Days = 3, .EstimatedCost = 150},
                New With {Key .Keywords = {"przegrzewa", "gorący", "głośno chodzi", "wyłącza się pod obciążeniem", "wentylator"}, .PriorityID = 2, .Days = 2, .EstimatedCost = 120},
                New With {Key .Keywords = {"nie widzi dysku", "problem z dyskiem", "wymiana dysku", "ssd", "dysk twardy", "odzyskiwanie danych"}, .PriorityID = 2, .Days = 3, .EstimatedCost = 200},
                New With {Key .Keywords = {"niebieski ekran", "bsod", "zawiesza się", "restartuje się"}, .PriorityID = 2, .Days = 3, .EstimatedCost = 150},
                New With {Key .Keywords = {"pęknięta obudowa", "wyłamany zawias", "uszkodzony port", "usb nie działa"}, .PriorityID = 1, .Days = 4, .EstimatedCost = 150},
                New With {Key .Keywords = {"klawiatura", "klawisze"}, .PriorityID = 1, .Days = 3, .EstimatedCost = 100},
                New With {Key .Keywords = {"wolno działa", "wirus", "reinstalacja", "instalacja systemu", "czyszczenie systemu", "odwirusowanie"}, .PriorityID = 1, .Days = 2, .EstimatedCost = 100}
            }

            For Each rule In rules
                For Each keyword In rule.Keywords
                    If description.Contains(keyword) Then
                        cmbPriority.SelectedValue = rule.PriorityID
                        dpDateEstimated.SelectedDate = DateTime.Now.AddDays(rule.Days)
                        txtCost.Text = rule.EstimatedCost.ToString("F2")
                        Return
                    End If
                Next
            Next
        End Sub
#End Region

#Region "Logika Zapisu (CRUD)"
        Private Sub btnSave_Click(sender As Object, e As RoutedEventArgs)
            If Not ValidateForm() Then Return

            editingOrder.ProblemDescription = txtProblemDescription.Text.Trim()
            editingOrder.AdminNotes = txtNotes.Text.Trim()
            editingOrder.StatusID = CType(cmbStatus.SelectedValue, Integer)
            editingOrder.PriorityID = CType(cmbPriority.SelectedValue, Integer)
            editingOrder.TechnicianID = CType(cmbTechnician.SelectedValue, Integer)
            editingOrder.EstimatedCompletionDate = dpDateEstimated.SelectedDate
            editingOrder.DateFinished = dpDateFinished.SelectedDate

            Dim costVal As Decimal
            If Decimal.TryParse(txtCost.Text, costVal) Then editingOrder.Cost = costVal
            Dim maxCostVal As Decimal
            If Decimal.TryParse(txtMaxCost.Text, maxCostVal) Then editingOrder.MaxCost = maxCostVal

            Try
                Using db As New AppContext()
                    If isEditMode Then
                        db.ServiceOrders.Update(editingOrder)
                        MessageBox.Show("Zmiany w zleceniu zostały pomyślnie zapisane.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information)
                    Else
                        Dim newDevice As New Device With {
                            .ClientID = selectedClient.ClientID,
                            .DeviceModelID = selectedDeviceModel.DeviceModelID,
                            .ManufacturerCode = txtManufacturerCode.Text.Trim()
                        }
                        editingOrder.Device = newDevice
                        db.Devices.Add(newDevice)
                        db.ServiceOrders.Add(editingOrder)
                        MessageBox.Show("Nowe zlecenie zostało pomyślnie dodane.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information)
                    End If

                    db.SaveChanges()
                    Me.DialogResult = True
                    Me.Close()
                End Using
            Catch ex As Exception
                MessageBox.Show("Błąd zapisu zlecenia: " & ex.Message & vbCrLf & ex.InnerException?.Message, "Błąd Bazy Danych", MessageBoxButton.OK, MessageBoxImage.Error)
            End Try
        End Sub

        Private Function ValidateForm() As Boolean
            If isEditMode Then
                ' W trybie edycji nie musimy walidować wyboru, bo dane są załadowane
            Else
                If selectedClient Is Nothing Then
                    MessageBox.Show("Proszę wybrać klienta.", "Błąd walidacji", MessageBoxButton.OK, MessageBoxImage.Warning)
                    Return False
                End If
                If selectedDeviceModel Is Nothing Then
                    MessageBox.Show("Proszę wybrać model urządzenia.", "Błąd walidacji", MessageBoxButton.OK, MessageBoxImage.Warning)
                    Return False
                End If
            End If

            If String.IsNullOrWhiteSpace(txtProblemDescription.Text) Then
                MessageBox.Show("Proszę podać opis problemu.", "Błąd walidacji", MessageBoxButton.OK, MessageBoxImage.Warning)
                Return False
            End If
            Return True
        End Function
#End Region

    End Class
End Namespace