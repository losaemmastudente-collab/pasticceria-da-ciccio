namespace PasticceriaGourmet
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.ListaDolci = new System.Windows.Forms.ListBox();
            this.BottoneAggiungi = new System.Windows.Forms.Button();
            this.ListaCarrello = new System.Windows.Forms.ListBox();
            this.BottoneGenera = new System.Windows.Forms.Button();
            this.ListaSpesa = new System.Windows.Forms.ListBox();
            this.TestoScontrino = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // ListaDolci
            // 
            this.ListaDolci.FormattingEnabled = true;
            this.ListaDolci.Location = new System.Drawing.Point(95, 44);
            this.ListaDolci.Name = "ListaDolci";
            this.ListaDolci.Size = new System.Drawing.Size(120, 95);
            this.ListaDolci.TabIndex = 0;
            // 
            // BottoneAggiungi
            // 
            this.BottoneAggiungi.Location = new System.Drawing.Point(298, 79);
            this.BottoneAggiungi.Name = "BottoneAggiungi";
            this.BottoneAggiungi.Size = new System.Drawing.Size(124, 23);
            this.BottoneAggiungi.TabIndex = 1;
            this.BottoneAggiungi.Text = "Aggiungi al carrello";
            this.BottoneAggiungi.UseVisualStyleBackColor = true;
            this.BottoneAggiungi.Click += new System.EventHandler(this.BottoneAggiungi_Click);
            // 
            // ListaCarrello
            // 
            this.ListaCarrello.FormattingEnabled = true;
            this.ListaCarrello.Location = new System.Drawing.Point(95, 149);
            this.ListaCarrello.Name = "ListaCarrello";
            this.ListaCarrello.Size = new System.Drawing.Size(120, 95);
            this.ListaCarrello.TabIndex = 2;
            // 
            // BottoneGenera
            // 
            this.BottoneGenera.Location = new System.Drawing.Point(298, 221);
            this.BottoneGenera.Name = "BottoneGenera";
            this.BottoneGenera.Size = new System.Drawing.Size(135, 23);
            this.BottoneGenera.TabIndex = 3;
            this.BottoneGenera.Text = "Genera scontrino";
            this.BottoneGenera.UseVisualStyleBackColor = true;
            // 
            // ListaSpesa
            // 
            this.ListaSpesa.FormattingEnabled = true;
            this.ListaSpesa.Location = new System.Drawing.Point(95, 270);
            this.ListaSpesa.Name = "ListaSpesa";
            this.ListaSpesa.Size = new System.Drawing.Size(120, 95);
            this.ListaSpesa.TabIndex = 4;
            // 
            // TestoScontrino
            // 
            this.TestoScontrino.Location = new System.Drawing.Point(298, 283);
            this.TestoScontrino.Multiline = true;
            this.TestoScontrino.Name = "TestoScontrino";
            this.TestoScontrino.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TestoScontrino.Size = new System.Drawing.Size(100, 20);
            this.TestoScontrino.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.TestoScontrino);
            this.Controls.Add(this.ListaSpesa);
            this.Controls.Add(this.BottoneGenera);
            this.Controls.Add(this.ListaCarrello);
            this.Controls.Add(this.BottoneAggiungi);
            this.Controls.Add(this.ListaDolci);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox ListaDolci;
        private System.Windows.Forms.Button BottoneAggiungi;
        private System.Windows.Forms.ListBox ListaCarrello;
        private System.Windows.Forms.Button BottoneGenera;
        private System.Windows.Forms.ListBox ListaSpesa;
        private System.Windows.Forms.TextBox TestoScontrino;
    }
}

