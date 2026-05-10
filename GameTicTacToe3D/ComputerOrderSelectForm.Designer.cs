using System.ComponentModel;

namespace GameTicTacToe3D;

partial class ComputerOrderSelectForm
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
        label1 = new System.Windows.Forms.Label();
        SuspendLayout();
        // 
        // button1
        // 
        button1.Anchor = System.Windows.Forms.AnchorStyles.None;
        button1.BackColor = System.Drawing.Color.Salmon;
        button1.Cursor = System.Windows.Forms.Cursors.Hand;
        button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        button1.Font = new System.Drawing.Font("Segoe UI", 20F);
        button1.Location = new System.Drawing.Point(290, 200);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(600, 200);
        button1.TabIndex = 0;
        button1.Text = "Хрестик";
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
        button2.Location = new System.Drawing.Point(290, 450);
        button2.Name = "button2";
        button2.Size = new System.Drawing.Size(600, 200);
        button2.TabIndex = 1;
        button2.Text = "Нулик";
        button2.UseVisualStyleBackColor = false;
        button2.Click += button2_Click;
        // 
        // button3
        // 
        button3.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
        button3.BackColor = System.Drawing.Color.Salmon;
        button3.Cursor = System.Windows.Forms.Cursors.Hand;
        button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        button3.Font = new System.Drawing.Font("Segoe UI", 10F);
        button3.Location = new System.Drawing.Point(1016, 12);
        button3.Name = "button3";
        button3.Size = new System.Drawing.Size(154, 67);
        button3.TabIndex = 2;
        button3.Text = "Меню";
        button3.UseVisualStyleBackColor = false;
        button3.Click += button3_Click;
        // 
        // label1
        // 
        label1.Anchor = System.Windows.Forms.AnchorStyles.None;
        label1.Font = new System.Drawing.Font("Segoe UI", 20F);
        label1.Location = new System.Drawing.Point(290, 100);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(600, 50);
        label1.TabIndex = 3;
        label1.Text = "Оберіть за кого почати?";
        label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // ComputerOrderSelectForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(1182, 853);
        Controls.Add(label1);
        Controls.Add(button3);
        Controls.Add(button2);
        Controls.Add(button1);
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Хрестики-нулики: вибір ходу";
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.Button button3;

    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.Button button2;

    #endregion
}