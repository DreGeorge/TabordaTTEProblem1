<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.txtTitle = New System.Windows.Forms.TextBox()
        Me.txtArtist = New System.Windows.Forms.TextBox()
        Me.cbGenre = New System.Windows.Forms.ComboBox()
        Me.txtDuration = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnAddTrack = New System.Windows.Forms.Button()
        Me.btnUpdateTrack = New System.Windows.Forms.Button()
        Me.btnDeleteTrack = New System.Windows.Forms.Button()
        Me.btnLoadTracks = New System.Windows.Forms.Button()
        Me.dgvAll = New System.Windows.Forms.DataGridView()
        Me.TextBoxHiddenId = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        CType(Me.dgvAll, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtTitle
        '
        Me.txtTitle.Location = New System.Drawing.Point(554, 60)
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.Size = New System.Drawing.Size(121, 20)
        Me.txtTitle.TabIndex = 0
        '
        'txtArtist
        '
        Me.txtArtist.Location = New System.Drawing.Point(554, 86)
        Me.txtArtist.Name = "txtArtist"
        Me.txtArtist.Size = New System.Drawing.Size(121, 20)
        Me.txtArtist.TabIndex = 1
        '
        'cbGenre
        '
        Me.cbGenre.FormattingEnabled = True
        Me.cbGenre.Items.AddRange(New Object() {"Pop", "Rock", "Jazz", "Hip-Hop", "Classical"})
        Me.cbGenre.Location = New System.Drawing.Point(554, 112)
        Me.cbGenre.Name = "cbGenre"
        Me.cbGenre.Size = New System.Drawing.Size(121, 21)
        Me.cbGenre.TabIndex = 2
        '
        'txtDuration
        '
        Me.txtDuration.Location = New System.Drawing.Point(554, 139)
        Me.txtDuration.Name = "txtDuration"
        Me.txtDuration.Size = New System.Drawing.Size(121, 20)
        Me.txtDuration.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(446, 60)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(84, 21)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Track Title"
        '
        'btnAddTrack
        '
        Me.btnAddTrack.Location = New System.Drawing.Point(81, 60)
        Me.btnAddTrack.Name = "btnAddTrack"
        Me.btnAddTrack.Size = New System.Drawing.Size(115, 47)
        Me.btnAddTrack.TabIndex = 8
        Me.btnAddTrack.Text = "Add Track"
        Me.btnAddTrack.UseVisualStyleBackColor = True
        '
        'btnUpdateTrack
        '
        Me.btnUpdateTrack.Location = New System.Drawing.Point(221, 60)
        Me.btnUpdateTrack.Name = "btnUpdateTrack"
        Me.btnUpdateTrack.Size = New System.Drawing.Size(115, 46)
        Me.btnUpdateTrack.TabIndex = 9
        Me.btnUpdateTrack.Text = "Update Track"
        Me.btnUpdateTrack.UseVisualStyleBackColor = True
        '
        'btnDeleteTrack
        '
        Me.btnDeleteTrack.Location = New System.Drawing.Point(221, 131)
        Me.btnDeleteTrack.Name = "btnDeleteTrack"
        Me.btnDeleteTrack.Size = New System.Drawing.Size(115, 46)
        Me.btnDeleteTrack.TabIndex = 10
        Me.btnDeleteTrack.Text = "Delete Track"
        Me.btnDeleteTrack.UseVisualStyleBackColor = True
        '
        'btnLoadTracks
        '
        Me.btnLoadTracks.Location = New System.Drawing.Point(81, 131)
        Me.btnLoadTracks.Name = "btnLoadTracks"
        Me.btnLoadTracks.Size = New System.Drawing.Size(115, 46)
        Me.btnLoadTracks.TabIndex = 11
        Me.btnLoadTracks.Text = "Load Tracks"
        Me.btnLoadTracks.UseVisualStyleBackColor = True
        '
        'dgvAll
        '
        Me.dgvAll.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvAll.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvAll.Location = New System.Drawing.Point(21, 197)
        Me.dgvAll.Name = "dgvAll"
        Me.dgvAll.Size = New System.Drawing.Size(742, 226)
        Me.dgvAll.TabIndex = 12
        '
        'TextBoxHiddenId
        '
        Me.TextBoxHiddenId.Location = New System.Drawing.Point(480, 12)
        Me.TextBoxHiddenId.Name = "TextBoxHiddenId"
        Me.TextBoxHiddenId.Size = New System.Drawing.Size(121, 20)
        Me.TextBoxHiddenId.TabIndex = 13
        Me.TextBoxHiddenId.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(446, 86)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(50, 21)
        Me.Label2.TabIndex = 14
        Me.Label2.Text = "Artist"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(446, 112)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(54, 21)
        Me.Label3.TabIndex = 15
        Me.Label3.Text = "Genre"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(446, 139)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(73, 21)
        Me.Label4.TabIndex = 16
        Me.Label4.Text = "Duration"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.TextBoxHiddenId)
        Me.Controls.Add(Me.dgvAll)
        Me.Controls.Add(Me.btnLoadTracks)
        Me.Controls.Add(Me.btnDeleteTrack)
        Me.Controls.Add(Me.btnUpdateTrack)
        Me.Controls.Add(Me.btnAddTrack)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtDuration)
        Me.Controls.Add(Me.cbGenre)
        Me.Controls.Add(Me.txtArtist)
        Me.Controls.Add(Me.txtTitle)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.dgvAll, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtTitle As TextBox
    Friend WithEvents txtArtist As TextBox
    Friend WithEvents cbGenre As ComboBox
    Friend WithEvents txtDuration As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnAddTrack As Button
    Friend WithEvents btnUpdateTrack As Button
    Friend WithEvents btnDeleteTrack As Button
    Friend WithEvents btnLoadTracks As Button
    Friend WithEvents dgvAll As DataGridView
    Friend WithEvents TextBoxHiddenId As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
End Class
