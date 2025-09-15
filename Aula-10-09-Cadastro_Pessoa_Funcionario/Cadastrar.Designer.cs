namespace Aula_10_09_Cadastro_Pessoa_Funcionario
{
    partial class Cadastrar
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelNome = new System.Windows.Forms.Label();
            this.labelSobrenome = new System.Windows.Forms.Label();
            this.textBoxNOME = new System.Windows.Forms.TextBox();
            this.textBoxSOBRENOME = new System.Windows.Forms.TextBox();
            this.bnt_CADASTRAR = new System.Windows.Forms.Button();
            this.bnt_ALTERAR = new System.Windows.Forms.Button();
            this.bnt_EXCLUIR = new System.Windows.Forms.Button();
            this.bnt_PESQUISAR = new System.Windows.Forms.Button();
            this.labelCPF = new System.Windows.Forms.Label();
            this.textBoxCEP = new System.Windows.Forms.TextBox();
            this.labelCEP = new System.Windows.Forms.Label();
            this.maskedTextBox1CPF = new System.Windows.Forms.MaskedTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxLOGRADOURO = new System.Windows.Forms.TextBox();
            this.textBoxCIDADE = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxBAIRRO = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBoxUF = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxNUMERO_RESIDENCIA = new System.Windows.Forms.TextBox();
            this.dataGridViewPESSOA = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPESSOA)).BeginInit();
            this.SuspendLayout();
            // 
            // labelNome
            // 
            this.labelNome.AutoSize = true;
            this.labelNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNome.Location = new System.Drawing.Point(26, 42);
            this.labelNome.Name = "labelNome";
            this.labelNome.Size = new System.Drawing.Size(47, 16);
            this.labelNome.TabIndex = 0;
            this.labelNome.Text = "Nome:";
            // 
            // labelSobrenome
            // 
            this.labelSobrenome.AutoSize = true;
            this.labelSobrenome.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSobrenome.Location = new System.Drawing.Point(477, 42);
            this.labelSobrenome.Name = "labelSobrenome";
            this.labelSobrenome.Size = new System.Drawing.Size(81, 16);
            this.labelSobrenome.TabIndex = 1;
            this.labelSobrenome.Text = "Sobrenome:";
            // 
            // textBoxNOME
            // 
            this.textBoxNOME.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxNOME.Location = new System.Drawing.Point(79, 38);
            this.textBoxNOME.Name = "textBoxNOME";
            this.textBoxNOME.Size = new System.Drawing.Size(361, 22);
            this.textBoxNOME.TabIndex = 2;
            // 
            // textBoxSOBRENOME
            // 
            this.textBoxSOBRENOME.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxSOBRENOME.Location = new System.Drawing.Point(564, 38);
            this.textBoxSOBRENOME.Name = "textBoxSOBRENOME";
            this.textBoxSOBRENOME.Size = new System.Drawing.Size(361, 22);
            this.textBoxSOBRENOME.TabIndex = 3;
            // 
            // bnt_CADASTRAR
            // 
            this.bnt_CADASTRAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bnt_CADASTRAR.Location = new System.Drawing.Point(1000, 38);
            this.bnt_CADASTRAR.Name = "bnt_CADASTRAR";
            this.bnt_CADASTRAR.Size = new System.Drawing.Size(166, 31);
            this.bnt_CADASTRAR.TabIndex = 4;
            this.bnt_CADASTRAR.Text = "Cadastrar";
            this.bnt_CADASTRAR.UseVisualStyleBackColor = true;
            this.bnt_CADASTRAR.Click += new System.EventHandler(this.bnt_CADASTRAR_Click);
            // 
            // bnt_ALTERAR
            // 
            this.bnt_ALTERAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bnt_ALTERAR.Location = new System.Drawing.Point(1000, 87);
            this.bnt_ALTERAR.Name = "bnt_ALTERAR";
            this.bnt_ALTERAR.Size = new System.Drawing.Size(166, 31);
            this.bnt_ALTERAR.TabIndex = 6;
            this.bnt_ALTERAR.Text = "Alterar";
            this.bnt_ALTERAR.UseVisualStyleBackColor = true;
            this.bnt_ALTERAR.Click += new System.EventHandler(this.bnt_ALTERAR_Click);
            // 
            // bnt_EXCLUIR
            // 
            this.bnt_EXCLUIR.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bnt_EXCLUIR.Location = new System.Drawing.Point(1000, 133);
            this.bnt_EXCLUIR.Name = "bnt_EXCLUIR";
            this.bnt_EXCLUIR.Size = new System.Drawing.Size(166, 31);
            this.bnt_EXCLUIR.TabIndex = 7;
            this.bnt_EXCLUIR.Text = "Excluir";
            this.bnt_EXCLUIR.UseVisualStyleBackColor = true;
            this.bnt_EXCLUIR.Click += new System.EventHandler(this.bnt_EXCLUIR_Click);
            // 
            // bnt_PESQUISAR
            // 
            this.bnt_PESQUISAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bnt_PESQUISAR.Location = new System.Drawing.Point(1000, 180);
            this.bnt_PESQUISAR.Name = "bnt_PESQUISAR";
            this.bnt_PESQUISAR.Size = new System.Drawing.Size(166, 31);
            this.bnt_PESQUISAR.TabIndex = 8;
            this.bnt_PESQUISAR.Text = "Pesquisar";
            this.bnt_PESQUISAR.UseVisualStyleBackColor = true;
            // 
            // labelCPF
            // 
            this.labelCPF.AutoSize = true;
            this.labelCPF.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCPF.Location = new System.Drawing.Point(26, 84);
            this.labelCPF.Name = "labelCPF";
            this.labelCPF.Size = new System.Drawing.Size(33, 16);
            this.labelCPF.TabIndex = 9;
            this.labelCPF.Text = "CPF";
            // 
            // textBoxCEP
            // 
            this.textBoxCEP.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxCEP.Location = new System.Drawing.Point(800, 83);
            this.textBoxCEP.Name = "textBoxCEP";
            this.textBoxCEP.Size = new System.Drawing.Size(125, 22);
            this.textBoxCEP.TabIndex = 11;
            this.textBoxCEP.TextChanged += new System.EventHandler(this.textBoxCEP_TextChanged);
            // 
            // labelCEP
            // 
            this.labelCEP.AutoSize = true;
            this.labelCEP.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCEP.Location = new System.Drawing.Point(760, 87);
            this.labelCEP.Name = "labelCEP";
            this.labelCEP.Size = new System.Drawing.Size(34, 16);
            this.labelCEP.TabIndex = 12;
            this.labelCEP.Text = "CEP";
            // 
            // maskedTextBox1CPF
            // 
            this.maskedTextBox1CPF.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskedTextBox1CPF.Location = new System.Drawing.Point(79, 84);
            this.maskedTextBox1CPF.Mask = "000,000,000-00";
            this.maskedTextBox1CPF.Name = "maskedTextBox1CPF";
            this.maskedTextBox1CPF.Size = new System.Drawing.Size(100, 22);
            this.maskedTextBox1CPF.TabIndex = 13;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(26, 130);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 16);
            this.label1.TabIndex = 14;
            this.label1.Text = "Logradouro:";
            // 
            // textBoxLOGRADOURO
            // 
            this.textBoxLOGRADOURO.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxLOGRADOURO.Location = new System.Drawing.Point(112, 129);
            this.textBoxLOGRADOURO.Name = "textBoxLOGRADOURO";
            this.textBoxLOGRADOURO.Size = new System.Drawing.Size(328, 22);
            this.textBoxLOGRADOURO.TabIndex = 15;
            // 
            // textBoxCIDADE
            // 
            this.textBoxCIDADE.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxCIDADE.Location = new System.Drawing.Point(564, 130);
            this.textBoxCIDADE.Name = "textBoxCIDADE";
            this.textBoxCIDADE.Size = new System.Drawing.Size(361, 22);
            this.textBoxCIDADE.TabIndex = 16;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(504, 133);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 16);
            this.label2.TabIndex = 17;
            this.label2.Text = "Cidade:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(749, 196);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(28, 16);
            this.label3.TabIndex = 21;
            this.label3.Text = "UF:";
            // 
            // textBoxBAIRRO
            // 
            this.textBoxBAIRRO.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxBAIRRO.Location = new System.Drawing.Point(79, 185);
            this.textBoxBAIRRO.Name = "textBoxBAIRRO";
            this.textBoxBAIRRO.Size = new System.Drawing.Size(361, 22);
            this.textBoxBAIRRO.TabIndex = 19;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(26, 185);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 16);
            this.label4.TabIndex = 18;
            this.label4.Text = "Bairro:";
            // 
            // comboBoxUF
            // 
            this.comboBoxUF.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxUF.FormattingEnabled = true;
            this.comboBoxUF.Items.AddRange(new object[] {
            "AC",
            "AL",
            "AP",
            "AM",
            "BA",
            "CE",
            "DF",
            "ES",
            "GO",
            "MA",
            "MT",
            "MS",
            "MG",
            "PA",
            "PB",
            "PR",
            "PE",
            "PI",
            "RJ",
            "RN",
            "RS",
            "RO",
            "RR",
            "SC",
            "SP",
            "SE",
            "TO"});
            this.comboBoxUF.Location = new System.Drawing.Point(783, 191);
            this.comboBoxUF.Name = "comboBoxUF";
            this.comboBoxUF.Size = new System.Drawing.Size(152, 24);
            this.comboBoxUF.TabIndex = 22;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(454, 191);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(143, 16);
            this.label5.TabIndex = 23;
            this.label5.Text = "Número da residência:";
            // 
            // textBoxNUMERO_RESIDENCIA
            // 
            this.textBoxNUMERO_RESIDENCIA.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxNUMERO_RESIDENCIA.Location = new System.Drawing.Point(603, 191);
            this.textBoxNUMERO_RESIDENCIA.Name = "textBoxNUMERO_RESIDENCIA";
            this.textBoxNUMERO_RESIDENCIA.Size = new System.Drawing.Size(125, 22);
            this.textBoxNUMERO_RESIDENCIA.TabIndex = 24;
            // 
            // dataGridViewPESSOA
            // 
            this.dataGridViewPESSOA.BackgroundColor = System.Drawing.Color.AliceBlue;
            this.dataGridViewPESSOA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPESSOA.Location = new System.Drawing.Point(29, 254);
            this.dataGridViewPESSOA.Name = "dataGridViewPESSOA";
            this.dataGridViewPESSOA.Size = new System.Drawing.Size(1137, 305);
            this.dataGridViewPESSOA.TabIndex = 25;
            this.dataGridViewPESSOA.DoubleClick += new System.EventHandler(this.dataGridViewPESSOA_DoubleClick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(1237, 634);
            this.Controls.Add(this.dataGridViewPESSOA);
            this.Controls.Add(this.textBoxNUMERO_RESIDENCIA);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.comboBoxUF);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBoxBAIRRO);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxCIDADE);
            this.Controls.Add(this.textBoxLOGRADOURO);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.maskedTextBox1CPF);
            this.Controls.Add(this.labelCEP);
            this.Controls.Add(this.textBoxCEP);
            this.Controls.Add(this.labelCPF);
            this.Controls.Add(this.bnt_PESQUISAR);
            this.Controls.Add(this.bnt_EXCLUIR);
            this.Controls.Add(this.bnt_ALTERAR);
            this.Controls.Add(this.bnt_CADASTRAR);
            this.Controls.Add(this.textBoxSOBRENOME);
            this.Controls.Add(this.textBoxNOME);
            this.Controls.Add(this.labelSobrenome);
            this.Controls.Add(this.labelNome);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPESSOA)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelNome;
        private System.Windows.Forms.Label labelSobrenome;
        private System.Windows.Forms.TextBox textBoxNOME;
        private System.Windows.Forms.TextBox textBoxSOBRENOME;
        private System.Windows.Forms.Button bnt_CADASTRAR;
        private System.Windows.Forms.Button bnt_ALTERAR;
        private System.Windows.Forms.Button bnt_EXCLUIR;
        private System.Windows.Forms.Button bnt_PESQUISAR;
        private System.Windows.Forms.Label labelCPF;
        private System.Windows.Forms.TextBox textBoxCEP;
        private System.Windows.Forms.Label labelCEP;
        private System.Windows.Forms.MaskedTextBox maskedTextBox1CPF;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxLOGRADOURO;
        private System.Windows.Forms.TextBox textBoxCIDADE;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxBAIRRO;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBoxUF;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxNUMERO_RESIDENCIA;
        private System.Windows.Forms.DataGridView dataGridViewPESSOA;
    }
}

