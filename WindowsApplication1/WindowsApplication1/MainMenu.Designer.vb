<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainMenu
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
        Me.btnLaporan = New System.Windows.Forms.Button()
        Me.btnDataPengembalian = New System.Windows.Forms.Button()
        Me.btnDataPinjaman = New System.Windows.Forms.Button()
        Me.btnDataAnggota = New System.Windows.Forms.Button()
        Me.btnDataBuku = New System.Windows.Forms.Button()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.panelSidebar = New System.Windows.Forms.Panel()
        Me.panelContent = New System.Windows.Forms.Panel()
        Me.panelSidebar.SuspendLayout()
        Me.panelContent.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnLaporan
        '
        Me.btnLaporan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLaporan.Location = New System.Drawing.Point(3, 219)
        Me.btnLaporan.Name = "btnLaporan"
        Me.btnLaporan.Size = New System.Drawing.Size(222, 45)
        Me.btnLaporan.TabIndex = 4
        Me.btnLaporan.Text = "Laporan"
        Me.btnLaporan.UseVisualStyleBackColor = True
        '
        'btnDataPengembalian
        '
        Me.btnDataPengembalian.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDataPengembalian.Location = New System.Drawing.Point(3, 165)
        Me.btnDataPengembalian.Name = "btnDataPengembalian"
        Me.btnDataPengembalian.Size = New System.Drawing.Size(222, 45)
        Me.btnDataPengembalian.TabIndex = 3
        Me.btnDataPengembalian.Text = "Data Pengembalian"
        Me.btnDataPengembalian.UseVisualStyleBackColor = True
        '
        'btnDataPinjaman
        '
        Me.btnDataPinjaman.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDataPinjaman.Location = New System.Drawing.Point(3, 111)
        Me.btnDataPinjaman.Name = "btnDataPinjaman"
        Me.btnDataPinjaman.Size = New System.Drawing.Size(222, 45)
        Me.btnDataPinjaman.TabIndex = 2
        Me.btnDataPinjaman.Text = "Data Pinjaman"
        Me.btnDataPinjaman.UseVisualStyleBackColor = True
        '
        'btnDataAnggota
        '
        Me.btnDataAnggota.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDataAnggota.Location = New System.Drawing.Point(3, 57)
        Me.btnDataAnggota.Name = "btnDataAnggota"
        Me.btnDataAnggota.Size = New System.Drawing.Size(222, 45)
        Me.btnDataAnggota.TabIndex = 1
        Me.btnDataAnggota.Text = "Data Anggota"
        Me.btnDataAnggota.UseVisualStyleBackColor = True
        '
        'btnDataBuku
        '
        Me.btnDataBuku.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDataBuku.Location = New System.Drawing.Point(3, 3)
        Me.btnDataBuku.Name = "btnDataBuku"
        Me.btnDataBuku.Size = New System.Drawing.Size(222, 45)
        Me.btnDataBuku.TabIndex = 0
        Me.btnDataBuku.Text = "Data Buku"
        Me.btnDataBuku.UseVisualStyleBackColor = True
        '
        'lblTitle
        '
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Padding = New System.Windows.Forms.Padding(0, 10, 0, 10)
        Me.lblTitle.Size = New System.Drawing.Size(800, 60)
        Me.lblTitle.TabIndex = 6
        Me.lblTitle.Text = "APLIKASI PERPUSTAKAAN"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'panelSidebar
        '
        Me.panelSidebar.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.panelSidebar.Controls.Add(Me.btnDataBuku)
        Me.panelSidebar.Controls.Add(Me.btnDataAnggota)
        Me.panelSidebar.Controls.Add(Me.btnDataPinjaman)
        Me.panelSidebar.Controls.Add(Me.btnDataPengembalian)
        Me.panelSidebar.Controls.Add(Me.btnLaporan)
        Me.panelSidebar.Location = New System.Drawing.Point(0, 60)
        Me.panelSidebar.Name = "panelSidebar"
        Me.panelSidebar.Size = New System.Drawing.Size(200, 390)
        Me.panelSidebar.TabIndex = 7
        '
        'panelContent
        '
        Me.panelContent.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.panelContent.Location = New System.Drawing.Point(200, 60)
        Me.panelContent.Name = "panelContent"
        Me.panelContent.Size = New System.Drawing.Size(600, 390)
        Me.panelContent.TabIndex = 8
        '
        'MainMenu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        ' Perbaiki layout panel
        Me.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.panelSidebar.Width = 200
        Me.panelContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Top

        ' Atur urutan Controls
        Me.Controls.Add(Me.panelContent)
        Me.Controls.Add(Me.panelSidebar)
        Me.Controls.Add(Me.lblTitle)
        Me.panelSidebar.ResumeLayout(False)
        Me.panelContent.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnLaporan As System.Windows.Forms.Button
    Friend WithEvents btnDataPengembalian As System.Windows.Forms.Button
    Friend WithEvents btnDataPinjaman As System.Windows.Forms.Button
    Friend WithEvents btnDataAnggota As System.Windows.Forms.Button
    Friend WithEvents btnDataBuku As System.Windows.Forms.Button
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents panelSidebar As System.Windows.Forms.Panel
    Friend WithEvents panelContent As System.Windows.Forms.Panel
End Class 