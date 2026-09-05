namespace SimuladorCanhao
{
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pctCanhao = new PictureBox();
            pctBala = new PictureBox();
            lblVx = new Label();
            lblVy = new Label();
            txtVx = new TextBox();
            txtVy = new TextBox();
            buttonAtirar = new Button();
            lblAlturaMax = new Label();
            timerSimulacao = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pctCanhao).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctBala).BeginInit();
            SuspendLayout();
            // 
            // pctCanhao
            // 
            pctCanhao.Image = (Image)resources.GetObject("pctCanhao.Image");
            pctCanhao.Location = new Point(26, 348);
            pctCanhao.Name = "pctCanhao";
            pctCanhao.Size = new Size(125, 62);
            pctCanhao.SizeMode = PictureBoxSizeMode.Zoom;
            pctCanhao.TabIndex = 0;
            pctCanhao.TabStop = false;
            // 
            // pctBala
            // 
            pctBala.BackColor = Color.Transparent;
            pctBala.Image = (Image)resources.GetObject("pctBala.Image");
            pctBala.Location = new Point(119, 327);
            pctBala.Name = "pctBala";
            pctBala.Size = new Size(30, 30);
            pctBala.SizeMode = PictureBoxSizeMode.Zoom;
            pctBala.TabIndex = 1;
            pctBala.TabStop = false;
            // 
            // lblVx
            // 
            lblVx.AutoSize = true;
            lblVx.Location = new Point(459, 22);
            lblVx.Name = "lblVx";
            lblVx.Size = new Size(134, 20);
            lblVx.TabIndex = 2;
            lblVx.Text = "Velocidade X(m/s):";
            // 
            // lblVy
            // 
            lblVy.AutoSize = true;
            lblVy.Location = new Point(460, 57);
            lblVy.Name = "lblVy";
            lblVy.Size = new Size(133, 20);
            lblVy.TabIndex = 3;
            lblVy.Text = "Velocidade Y(m/s):";
            // 
            // txtVx
            // 
            txtVx.Location = new Point(599, 19);
            txtVx.Name = "txtVx";
            txtVx.Size = new Size(125, 27);
            txtVx.TabIndex = 4;
            // 
            // txtVy
            // 
            txtVy.Location = new Point(599, 57);
            txtVy.Name = "txtVy";
            txtVy.Size = new Size(125, 27);
            txtVy.TabIndex = 5;
            // 
            // buttonAtirar
            // 
            buttonAtirar.Location = new Point(119, 159);
            buttonAtirar.Name = "buttonAtirar";
            buttonAtirar.Size = new Size(104, 50);
            buttonAtirar.TabIndex = 6;
            buttonAtirar.Text = "ATIRAR";
            buttonAtirar.UseVisualStyleBackColor = true;
            buttonAtirar.Click += buttonAtirar_Click;
            // 
            // lblAlturaMax
            // 
            lblAlturaMax.AutoSize = true;
            lblAlturaMax.Location = new Point(216, 44);
            lblAlturaMax.Name = "lblAlturaMax";
            lblAlturaMax.Size = new Size(125, 20);
            lblAlturaMax.TabIndex = 7;
            lblAlturaMax.Text = "ALTURA MÁXIMA";
            // 
            // timerSimulacao
            // 
            timerSimulacao.Interval = 20;
            timerSimulacao.Tick += timerSimulacao_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblAlturaMax);
            Controls.Add(buttonAtirar);
            Controls.Add(txtVy);
            Controls.Add(txtVx);
            Controls.Add(lblVy);
            Controls.Add(lblVx);
            Controls.Add(pctBala);
            Controls.Add(pctCanhao);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pctCanhao).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctBala).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pctCanhao;
        private PictureBox pctBala;
        private Label lblVx;
        private Label lblVy;
        private TextBox txtVx;
        private TextBox txtVy;
        private Button buttonAtirar;
        private Label lblAlturaMax;
        private System.Windows.Forms.Timer timerSimulacao;
    }
}
