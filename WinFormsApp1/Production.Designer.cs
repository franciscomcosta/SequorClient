namespace SequorFrontend
{
    partial class Production
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            panel1 = new Panel();
            getProductionButton = new Button();
            setProductionButton = new Button();
            setProductionForm = new Panel();
            orderSelectedLabel = new Label();
            orderSelectedTitleLabel = new Label();
            sendProductionButton = new Button();
            quantityToSendInput = new TextBox();
            quantityToSendTitle = new Label();
            materialsCb = new ComboBox();
            materialsAvalibleLabel = new Label();
            productImage = new PictureBox();
            productImageTitleLabel = new Label();
            quantityLabel = new Label();
            quantityTitleLabel = new Label();
            productNameLabel = new Label();
            productTitleLabel = new Label();
            setProductionOrder = new Button();
            ordersAvalibleTitleLabel = new Label();
            listOrdersButton = new Button();
            ordersCb = new ComboBox();
            label1 = new Label();
            getProductionForm = new Panel();
            productionsGridView = new DataGridView();
            searchButton = new Button();
            emailToSearch = new TextBox();
            emailToSearchTitleLabel = new Label();
            label2 = new Label();
            panel1.SuspendLayout();
            setProductionForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)productImage).BeginInit();
            getProductionForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)productionsGridView).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(51, 51, 76);
            panel1.Controls.Add(getProductionButton);
            panel1.Controls.Add(setProductionButton);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 450);
            panel1.TabIndex = 0;
            // 
            // getProductionButton
            // 
            getProductionButton.BackColor = Color.FromArgb(36, 36, 50);
            getProductionButton.Dock = DockStyle.Top;
            getProductionButton.FlatStyle = FlatStyle.Flat;
            getProductionButton.Font = new Font("Verdana", 9F, FontStyle.Bold);
            getProductionButton.ForeColor = SystemColors.ButtonHighlight;
            getProductionButton.Location = new Point(0, 57);
            getProductionButton.Name = "getProductionButton";
            getProductionButton.Size = new Size(200, 57);
            getProductionButton.TabIndex = 1;
            getProductionButton.Text = "Relatório produtivo";
            getProductionButton.UseVisualStyleBackColor = false;
            getProductionButton.Click += getProductionButton_Click;
            // 
            // setProductionButton
            // 
            setProductionButton.BackColor = Color.FromArgb(36, 36, 50);
            setProductionButton.Dock = DockStyle.Top;
            setProductionButton.FlatStyle = FlatStyle.Flat;
            setProductionButton.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            setProductionButton.ForeColor = SystemColors.ButtonHighlight;
            setProductionButton.Location = new Point(0, 0);
            setProductionButton.Name = "setProductionButton";
            setProductionButton.Size = new Size(200, 57);
            setProductionButton.TabIndex = 0;
            setProductionButton.Text = "Apontamento de produção";
            setProductionButton.UseVisualStyleBackColor = false;
            setProductionButton.Click += setProductionButton_Click;
            // 
            // setProductionForm
            // 
            setProductionForm.BackColor = Color.FromArgb(224, 224, 224);
            setProductionForm.Controls.Add(orderSelectedLabel);
            setProductionForm.Controls.Add(orderSelectedTitleLabel);
            setProductionForm.Controls.Add(sendProductionButton);
            setProductionForm.Controls.Add(quantityToSendInput);
            setProductionForm.Controls.Add(quantityToSendTitle);
            setProductionForm.Controls.Add(materialsCb);
            setProductionForm.Controls.Add(materialsAvalibleLabel);
            setProductionForm.Controls.Add(productImage);
            setProductionForm.Controls.Add(productImageTitleLabel);
            setProductionForm.Controls.Add(quantityLabel);
            setProductionForm.Controls.Add(quantityTitleLabel);
            setProductionForm.Controls.Add(productNameLabel);
            setProductionForm.Controls.Add(productTitleLabel);
            setProductionForm.Controls.Add(setProductionOrder);
            setProductionForm.Controls.Add(ordersAvalibleTitleLabel);
            setProductionForm.Controls.Add(listOrdersButton);
            setProductionForm.Controls.Add(ordersCb);
            setProductionForm.Controls.Add(label1);
            setProductionForm.Dock = DockStyle.Fill;
            setProductionForm.Location = new Point(0, 0);
            setProductionForm.Name = "setProductionForm";
            setProductionForm.Size = new Size(800, 450);
            setProductionForm.TabIndex = 1;
            // 
            // orderSelectedLabel
            // 
            orderSelectedLabel.AutoSize = true;
            orderSelectedLabel.BackColor = Color.Transparent;
            orderSelectedLabel.Font = new Font("Verdana", 10F, FontStyle.Bold);
            orderSelectedLabel.ForeColor = Color.FromArgb(36, 36, 50);
            orderSelectedLabel.Location = new Point(687, 68);
            orderSelectedLabel.Name = "orderSelectedLabel";
            orderSelectedLabel.Size = new Size(15, 17);
            orderSelectedLabel.TabIndex = 17;
            orderSelectedLabel.Text = "-";
            // 
            // orderSelectedTitleLabel
            // 
            orderSelectedTitleLabel.AutoSize = true;
            orderSelectedTitleLabel.BackColor = Color.Transparent;
            orderSelectedTitleLabel.Font = new Font("Verdana", 10F, FontStyle.Bold);
            orderSelectedTitleLabel.ForeColor = Color.FromArgb(36, 36, 50);
            orderSelectedTitleLabel.Location = new Point(520, 68);
            orderSelectedTitleLabel.Name = "orderSelectedTitleLabel";
            orderSelectedTitleLabel.Size = new Size(161, 17);
            orderSelectedTitleLabel.TabIndex = 16;
            orderSelectedTitleLabel.Text = "Ordem selecionada:";
            // 
            // sendProductionButton
            // 
            sendProductionButton.BackColor = Color.FromArgb(36, 36, 50);
            sendProductionButton.Font = new Font("Verdana", 10F, FontStyle.Bold);
            sendProductionButton.ForeColor = Color.WhiteSmoke;
            sendProductionButton.Location = new Point(278, 345);
            sendProductionButton.Name = "sendProductionButton";
            sendProductionButton.Size = new Size(135, 54);
            sendProductionButton.TabIndex = 15;
            sendProductionButton.Text = "Apontar";
            sendProductionButton.UseVisualStyleBackColor = false;
            sendProductionButton.Click += sendProductionButton_Click;
            // 
            // quantityToSendInput
            // 
            quantityToSendInput.Location = new Point(296, 298);
            quantityToSendInput.Name = "quantityToSendInput";
            quantityToSendInput.Size = new Size(100, 23);
            quantityToSendInput.TabIndex = 14;
            // 
            // quantityToSendTitle
            // 
            quantityToSendTitle.AutoSize = true;
            quantityToSendTitle.BackColor = Color.Transparent;
            quantityToSendTitle.Font = new Font("Verdana", 10F, FontStyle.Bold);
            quantityToSendTitle.ForeColor = Color.FromArgb(36, 36, 50);
            quantityToSendTitle.Location = new Point(261, 263);
            quantityToSendTitle.Name = "quantityToSendTitle";
            quantityToSendTitle.Size = new Size(177, 17);
            quantityToSendTitle.TabIndex = 13;
            quantityToSendTitle.Text = "Quantidade à apontar";
            // 
            // materialsCb
            // 
            materialsCb.FormattingEnabled = true;
            materialsCb.Location = new Point(253, 215);
            materialsCb.Name = "materialsCb";
            materialsCb.Size = new Size(191, 23);
            materialsCb.TabIndex = 12;
            // 
            // materialsAvalibleLabel
            // 
            materialsAvalibleLabel.AutoSize = true;
            materialsAvalibleLabel.BackColor = Color.Transparent;
            materialsAvalibleLabel.Font = new Font("Verdana", 10F, FontStyle.Bold);
            materialsAvalibleLabel.ForeColor = Color.FromArgb(36, 36, 50);
            materialsAvalibleLabel.Location = new Point(267, 186);
            materialsAvalibleLabel.Name = "materialsAvalibleLabel";
            materialsAvalibleLabel.Size = new Size(168, 17);
            materialsAvalibleLabel.TabIndex = 11;
            materialsAvalibleLabel.Text = "Materiais disponíveis";
            // 
            // productImage
            // 
            productImage.BackColor = Color.Silver;
            productImage.Location = new Point(530, 196);
            productImage.Name = "productImage";
            productImage.Size = new Size(248, 232);
            productImage.TabIndex = 10;
            productImage.TabStop = false;
            // 
            // productImageTitleLabel
            // 
            productImageTitleLabel.AutoSize = true;
            productImageTitleLabel.BackColor = Color.Transparent;
            productImageTitleLabel.Font = new Font("Verdana", 10F, FontStyle.Bold);
            productImageTitleLabel.ForeColor = Color.FromArgb(36, 36, 50);
            productImageTitleLabel.Location = new Point(520, 166);
            productImageTitleLabel.Name = "productImageTitleLabel";
            productImageTitleLabel.Size = new Size(78, 17);
            productImageTitleLabel.TabIndex = 9;
            productImageTitleLabel.Text = "Imagem:";
            // 
            // quantityLabel
            // 
            quantityLabel.AutoSize = true;
            quantityLabel.BackColor = Color.Transparent;
            quantityLabel.Font = new Font("Verdana", 10F, FontStyle.Bold);
            quantityLabel.ForeColor = Color.FromArgb(36, 36, 50);
            quantityLabel.Location = new Point(629, 131);
            quantityLabel.Name = "quantityLabel";
            quantityLabel.Size = new Size(15, 17);
            quantityLabel.TabIndex = 8;
            quantityLabel.Text = "-";
            // 
            // quantityTitleLabel
            // 
            quantityTitleLabel.AutoSize = true;
            quantityTitleLabel.BackColor = Color.Transparent;
            quantityTitleLabel.Font = new Font("Verdana", 10F, FontStyle.Bold);
            quantityTitleLabel.ForeColor = Color.FromArgb(36, 36, 50);
            quantityTitleLabel.Location = new Point(520, 131);
            quantityTitleLabel.Name = "quantityTitleLabel";
            quantityTitleLabel.Size = new Size(103, 17);
            quantityTitleLabel.TabIndex = 7;
            quantityTitleLabel.Text = "Quantidade:";
            // 
            // productNameLabel
            // 
            productNameLabel.AutoSize = true;
            productNameLabel.BackColor = Color.Transparent;
            productNameLabel.Font = new Font("Verdana", 10F, FontStyle.Bold);
            productNameLabel.ForeColor = Color.FromArgb(36, 36, 50);
            productNameLabel.Location = new Point(603, 97);
            productNameLabel.Name = "productNameLabel";
            productNameLabel.Size = new Size(15, 17);
            productNameLabel.TabIndex = 6;
            productNameLabel.Text = "-";
            // 
            // productTitleLabel
            // 
            productTitleLabel.AutoSize = true;
            productTitleLabel.BackColor = Color.Transparent;
            productTitleLabel.Font = new Font("Verdana", 10F, FontStyle.Bold);
            productTitleLabel.ForeColor = Color.FromArgb(36, 36, 50);
            productTitleLabel.Location = new Point(520, 97);
            productTitleLabel.Name = "productTitleLabel";
            productTitleLabel.Size = new Size(77, 17);
            productTitleLabel.TabIndex = 5;
            productTitleLabel.Text = "Produto:";
            // 
            // setProductionOrder
            // 
            setProductionOrder.BackColor = Color.FromArgb(36, 36, 50);
            setProductionOrder.Font = new Font("Verdana", 7F, FontStyle.Bold);
            setProductionOrder.ForeColor = Color.WhiteSmoke;
            setProductionOrder.Location = new Point(354, 131);
            setProductionOrder.Name = "setProductionOrder";
            setProductionOrder.Size = new Size(86, 38);
            setProductionOrder.TabIndex = 4;
            setProductionOrder.Text = "Escolher Ordem";
            setProductionOrder.UseVisualStyleBackColor = false;
            setProductionOrder.Click += setProductionOrder_Click;
            // 
            // ordersAvalibleTitleLabel
            // 
            ordersAvalibleTitleLabel.AutoSize = true;
            ordersAvalibleTitleLabel.BackColor = Color.Transparent;
            ordersAvalibleTitleLabel.Font = new Font("Verdana", 10F, FontStyle.Bold);
            ordersAvalibleTitleLabel.ForeColor = Color.FromArgb(36, 36, 50);
            ordersAvalibleTitleLabel.Location = new Point(267, 68);
            ordersAvalibleTitleLabel.Name = "ordersAvalibleTitleLabel";
            ordersAvalibleTitleLabel.Size = new Size(155, 17);
            ordersAvalibleTitleLabel.TabIndex = 3;
            ordersAvalibleTitleLabel.Text = "Ordens disponíveis";
            // 
            // listOrdersButton
            // 
            listOrdersButton.BackColor = Color.FromArgb(36, 36, 50);
            listOrdersButton.Font = new Font("Verdana", 7F, FontStyle.Bold);
            listOrdersButton.ForeColor = Color.WhiteSmoke;
            listOrdersButton.Location = new Point(249, 131);
            listOrdersButton.Name = "listOrdersButton";
            listOrdersButton.Size = new Size(86, 38);
            listOrdersButton.TabIndex = 2;
            listOrdersButton.Text = "Listar Ordens";
            listOrdersButton.UseVisualStyleBackColor = false;
            listOrdersButton.Click += listOrdersButton_Click;
            // 
            // ordersCb
            // 
            ordersCb.FormattingEnabled = true;
            ordersCb.Location = new Point(249, 91);
            ordersCb.Name = "ordersCb";
            ordersCb.Size = new Size(191, 23);
            ordersCb.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Verdana", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(36, 36, 50);
            label1.Location = new Point(398, 20);
            label1.Name = "label1";
            label1.Size = new Size(216, 17);
            label1.TabIndex = 0;
            label1.Text = "Apontamento de produção";
            // 
            // getProductionForm
            // 
            getProductionForm.Controls.Add(productionsGridView);
            getProductionForm.Controls.Add(searchButton);
            getProductionForm.Controls.Add(emailToSearch);
            getProductionForm.Controls.Add(emailToSearchTitleLabel);
            getProductionForm.Controls.Add(label2);
            getProductionForm.Dock = DockStyle.Fill;
            getProductionForm.Location = new Point(200, 0);
            getProductionForm.Name = "getProductionForm";
            getProductionForm.Size = new Size(600, 450);
            getProductionForm.TabIndex = 18;
            // 
            // productionsGridView
            // 
            productionsGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            productionsGridView.Location = new Point(36, 117);
            productionsGridView.Name = "productionsGridView";
            productionsGridView.Size = new Size(521, 274);
            productionsGridView.TabIndex = 4;
            // 
            // searchButton
            // 
            searchButton.BackColor = Color.FromArgb(51, 51, 76);
            searchButton.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            searchButton.ForeColor = Color.FromArgb(224, 224, 224);
            searchButton.Location = new Point(458, 42);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(120, 45);
            searchButton.TabIndex = 3;
            searchButton.Text = "Pesquisar";
            searchButton.UseVisualStyleBackColor = false;
            searchButton.Click += searchButton_Click;
            // 
            // emailToSearch
            // 
            emailToSearch.Location = new Point(116, 55);
            emailToSearch.Name = "emailToSearch";
            emailToSearch.Size = new Size(307, 23);
            emailToSearch.TabIndex = 2;
            // 
            // emailToSearchTitleLabel
            // 
            emailToSearchTitleLabel.AutoSize = true;
            emailToSearchTitleLabel.Font = new Font("Verdana", 10F, FontStyle.Bold);
            emailToSearchTitleLabel.ForeColor = Color.FromArgb(36, 36, 50);
            emailToSearchTitleLabel.Location = new Point(36, 57);
            emailToSearchTitleLabel.Name = "emailToSearchTitleLabel";
            emailToSearchTitleLabel.Size = new Size(55, 17);
            emailToSearchTitleLabel.TabIndex = 1;
            emailToSearchTitleLabel.Text = "Email:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(36, 36, 50);
            label2.Location = new Point(221, 20);
            label2.Name = "label2";
            label2.Size = new Size(159, 17);
            label2.TabIndex = 0;
            label2.Text = "Relatório produtivo";
            // 
            // Production
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(getProductionForm);
            Controls.Add(panel1);
            Controls.Add(setProductionForm);
            Name = "Production";
            Text = "Production";
            Load += Production_Load;
            panel1.ResumeLayout(false);
            setProductionForm.ResumeLayout(false);
            setProductionForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)productImage).EndInit();
            getProductionForm.ResumeLayout(false);
            getProductionForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)productionsGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button setProductionButton;
        private Button getProductionButton;
        private Panel setProductionForm;
        private Label label1;
        private Button listOrdersButton;
        private ComboBox ordersCb;
        private Label ordersAvalibleTitleLabel;
        private Button setProductionOrder;
        private Label productNameLabel;
        private Label productTitleLabel;
        private Label quantityLabel;
        private Label quantityTitleLabel;
        private PictureBox productImage;
        private Label productImageTitleLabel;
        private ComboBox materialsCb;
        private Label materialsAvalibleLabel;
        private Label quantityToSendTitle;
        private TextBox quantityToSendInput;
        private Button sendProductionButton;
        private Label orderSelectedLabel;
        private Label orderSelectedTitleLabel;
        private Panel getProductionForm;
        private Label label2;
        private Button searchButton;
        private TextBox emailToSearch;
        private Label emailToSearchTitleLabel;
        private DataGridView productionsGridView;
    }
}