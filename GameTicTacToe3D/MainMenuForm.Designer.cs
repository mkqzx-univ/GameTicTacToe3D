using System.ComponentModel;

namespace GameTicTacToe3D;

partial class MainMenuForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        button1 = new System.Windows.Forms.Button();
        button2 = new System.Windows.Forms.Button();
        button3 = new System.Windows.Forms.Button();
        button4 = new System.Windows.Forms.Button();
        SuspendLayout();
        // 
        // button1
        // 
        button1.Anchor = System.Windows.Forms.AnchorStyles.None;
        button1.BackColor = System.Drawing.Color.Salmon;
        button1.Cursor = System.Windows.Forms.Cursors.Hand;
        button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        button1.Font = new System.Drawing.Font("Segoe UI", 20F);
        button1.Location = new System.Drawing.Point(290, 120);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(600, 200);
        button1.TabIndex = 0;
        button1.Text = "Гравець проти гравця";
        button1.UseVisualStyleBackColor = false;
        button1.Click += button1_Click;
        // 
        // button2
        // 
        button2.Anchor = System.Windows.Forms.AnchorStyles.None;
        button2.BackColor = System.Drawing.Color.LightSkyBlue;
        button2.Cursor = System.Windows.Forms.Cursors.Hand;
        button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        button2.Font = new System.Drawing.Font("Segoe UI", 20F);
        button2.Location = new System.Drawing.Point(290, 370);
        button2.Name = "button2";
        button2.Size = new System.Drawing.Size(600, 200);
        button2.TabIndex = 1;
        button2.Text = "Гравець проти комп\'ютера";
        button2.UseVisualStyleBackColor = false;
        button2.Click += button2_Click;
        // 
        // button3
        // 
        button3.Anchor = System.Windows.Forms.AnchorStyles.None;
        button3.BackColor = System.Drawing.SystemColors.ButtonFace;
        button3.Cursor = System.Windows.Forms.Cursors.Hand;
        button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        button3.Font = new System.Drawing.Font("Segoe UI", 18F);
        button3.Location = new System.Drawing.Point(290, 640);
        button3.Name = "button3";
        button3.Size = new System.Drawing.Size(275, 120);
        button3.TabIndex = 2;
        button3.Text = "Вихід";
        button3.UseVisualStyleBackColor = false;
        button3.Click += button3_Click;
        // 
        // button4
        // 
        button4.Anchor = System.Windows.Forms.AnchorStyles.None;
        button4.BackColor = System.Drawing.SystemColors.ButtonFace;
        button4.Cursor = System.Windows.Forms.Cursors.Hand;
        button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        button4.Font = new System.Drawing.Font("Segoe UI", 18F);
        button4.Location = new System.Drawing.Point(615, 640);
        button4.Name = "button4";
        button4.Size = new System.Drawing.Size(275, 120);
        button4.TabIndex = 3;
        button4.Text = "Логи";
        button4.UseVisualStyleBackColor = false;
        button4.Click += button4_Click;
        // 
        // MainMenuForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(1182, 853);
        Controls.Add(button4);
        Controls.Add(button3);
        Controls.Add(button2);
        Controls.Add(button1);
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Хрестики-нулики: вибір режиму";
        ResumeLayout(false);
    }

    private System.Windows.Forms.Button button3;
    private System.Windows.Forms.Button button4;

    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.Button button2;

    #endregion
}