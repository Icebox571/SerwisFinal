Imports System.Windows
Imports System.Windows.Input

Namespace SerwisFinal
    Public Class DeviceModelEditWindow

#Region "Zmienne i właściwości"
        Private isEditMode As Boolean = False
        Private editingModel As DeviceModel
#End Region

#Region "Konstruktory i Zdarzenia Okna"
        ' Konstruktor dla trybu DODAWANIA
        Public Sub New()
            InitializeComponent()
            isEditMode = False
            editingModel = New DeviceModel()
        End Sub

        ' Konstruktor dla trybu EDYCJI
        Public Sub New(modelId As Integer)
            InitializeComponent()
            isEditMode = True
            LoadModelData(modelId)
        End Sub

        Private Sub Window_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded
            LoadComboBoxes()
            SetupWindow()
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
        Private Sub LoadComboBoxes()
            Try
                Using db As New AppContext()
                    cmbCategory.ItemsSource = db.Categories.OrderBy(Function(c) c.Name).ToList()
                    cmbCategory.DisplayMemberPath = "Name"
                    cmbCategory.SelectedValuePath = "CategoryID"

                    cmbManufacturer.ItemsSource = db.Manufacturers.OrderBy(Function(m) m.Name).ToList()
                    cmbManufacturer.DisplayMemberPath = "Name"
                    cmbManufacturer.SelectedValuePath = "ManufacturerID"
                End Using
            Catch ex As Exception
                MessageBox.Show("Błąd ładowania kategorii lub producentów: " & ex.Message, "Błąd", MessageBoxButton.OK, MessageBoxImage.Error)
            End Try
        End Sub

        Private Sub LoadModelData(modelId As Integer)
            Try
                Using db As New AppContext()
                    editingModel = db.DeviceModels.Find(modelId)
                End Using
                If editingModel Is Nothing Then
                    MessageBox.Show("Nie znaleziono modelu o podanym ID.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error)
                    Me.Close()
                End If
            Catch ex As Exception
                MessageBox.Show("Błąd ładowania danych modelu: " & ex.Message, "Błąd", MessageBoxButton.OK, MessageBoxImage.Error)
                Me.Close()
            End Try
        End Sub

        Private Sub SetupWindow()
            If isEditMode Then
                lblWindowTitle.Text = "Edytuj model"
                btnSave.Content = "Zapisz zmiany"
                txtName.Text = editingModel.Name
                cmbCategory.SelectedValue = editingModel.CategoryID
                cmbManufacturer.SelectedValue = editingModel.ManufacturerID
            Else
                lblWindowTitle.Text = "Dodaj nowy model"
                btnSave.Content = "Dodaj model"
            End If
        End Sub
#End Region

#Region "Logika Zapisu"
        Private Sub btnSave_Click(sender As Object, e As RoutedEventArgs)
            If String.IsNullOrWhiteSpace(txtName.Text) OrElse cmbCategory.SelectedItem Is Nothing OrElse cmbManufacturer.SelectedItem Is Nothing Then
                MessageBox.Show("Wszystkie pola są wymagane.", "Błąd walidacji", MessageBoxButton.OK, MessageBoxImage.Warning)
                Return
            End If

            editingModel.Name = txtName.Text.Trim()
            editingModel.CategoryID = CType(cmbCategory.SelectedValue, Integer)
            editingModel.ManufacturerID = CType(cmbManufacturer.SelectedValue, Integer)

            Try
                Using db As New AppContext()
                    If isEditMode Then
                        db.DeviceModels.Update(editingModel)
                    Else
                        db.DeviceModels.Add(editingModel)
                    End If
                    db.SaveChanges()
                End Using
                Me.DialogResult = True
                Me.Close()
            Catch ex As Exception
                MessageBox.Show("Błąd zapisu modelu: " & ex.Message, "Błąd", MessageBoxButton.OK, MessageBoxImage.Error)
            End Try
        End Sub
#End Region

    End Class
End Namespace