namespace VoyagerMuxer.UI;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        btnAnalizar = new Button();
        btnMux = new Button();
        btnVideo = new Button();
        btnAudio = new Button();
        lblVideoFR = new Label();
        lblAudioFR = new Label();
        SuspendLayout();
        // 
        // btnAnalizar
        // 
        btnAnalizar.Location = new Point(135, 62);
        btnAnalizar.Name = "btnAnalizar";
        btnAnalizar.Size = new Size(94, 29);
        btnAnalizar.TabIndex = 0;
        btnAnalizar.Text = "Analizar";
        btnAnalizar.UseVisualStyleBackColor = true;
        btnAnalizar.Click += btnAnalizar_Click;
        // 
        // btnMux
        // 
        btnMux.Location = new Point(41, 244);
        btnMux.Name = "btnMux";
        btnMux.Size = new Size(204, 29);
        btnMux.TabIndex = 1;
        btnMux.Text = "Unir MKV";
        btnMux.UseVisualStyleBackColor = true;
        btnMux.Click += btnMux_Click;
        // 
        // btnVideo
        // 
        btnVideo.Location = new Point(41, 153);
        btnVideo.Name = "btnVideo";
        btnVideo.Size = new Size(204, 30);
        btnVideo.TabIndex = 2;
        btnVideo.Text = "Seleccionar Video";
        btnVideo.UseVisualStyleBackColor = true;
        btnVideo.Click += btnVideo_Click;
        // 
        // btnAudio
        // 
        btnAudio.Location = new Point(41, 189);
        btnAudio.Name = "btnAudio";
        btnAudio.Size = new Size(204, 29);
        btnAudio.TabIndex = 3;
        btnAudio.Text = "Seleccionar Audio";
        btnAudio.UseVisualStyleBackColor = true;
        btnAudio.Click += btnAudio_Click;
        // 
        // lblVideoFR
        // 
        lblVideoFR.AutoSize = true;
        lblVideoFR.Location = new Point(251, 158);
        lblVideoFR.Name = "lblVideoFR";
        lblVideoFR.Size = new Size(127, 20);
        lblVideoFR.TabIndex = 4;
        lblVideoFR.Text = "Video Frame Rate";
        // 
        // lblAudioFR
        // 
        lblAudioFR.AutoSize = true;
        lblAudioFR.Location = new Point(251, 193);
        lblAudioFR.Name = "lblAudioFR";
        lblAudioFR.Size = new Size(128, 20);
        lblAudioFR.TabIndex = 5;
        lblAudioFR.Text = "Audio Frame Rate";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1045, 500);
        Controls.Add(lblAudioFR);
        Controls.Add(lblVideoFR);
        Controls.Add(btnAudio);
        Controls.Add(btnVideo);
        Controls.Add(btnMux);
        Controls.Add(btnAnalizar);
        Name = "Form1";
        Text = "Form1";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button btnAnalizar;
    private Button btnMux;
    private Button btnVideo;
    private Button btnAudio;
    private Label lblVideoFR;
    private Label lblAudioFR;
}
