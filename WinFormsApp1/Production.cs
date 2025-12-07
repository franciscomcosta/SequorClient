using System.Text.Json;
using System.Diagnostics;

namespace SequorFrontend
{
    public partial class Production : Form
    {

        private readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        private List<DTOs.OrderResponseDto> orders = [];
        private Requests req;
        private readonly string email;
        private DTOs.OrderResponseDto? currentOrder;
        private Stopwatch cycleTimeTimer = new Stopwatch();
        private System.Windows.Forms.Timer cycleCheckTimer = new System.Windows.Forms.Timer();
        public Production(string email)
        {
            InitializeComponent();
            this.email = email;
            string url = "http://localhost:5173";
            this.req = new(url);
        }

        private void getProductionButton_Click(object sender, EventArgs e)
        {
            setProductionForm.Visible = false;
            getProductionForm.Visible = true;
        }

        private void setProductionButton_Click(object sender, EventArgs e)
        {
            getProductionForm.Visible = false;
            setProductionForm.Visible = true;
        }

        private void Production_Load(object sender, EventArgs e)
        {
            setProductionForm.Visible = true;
            getProductionForm.Visible = false;
            emailToSearch.Text = this.email;
            cycleCheckTimer.Interval = 500;
            cycleCheckTimer.Tick += CycleCheckTimer_Tick;
            sendProductionButton.Enabled = false;
            sendProductionButton.BackColor = Color.FromArgb(64, 0, 0);
        }

        private void CycleCheckTimer_Tick(object? sender, EventArgs e)
        {
            if (currentOrder == null)
            {
                sendProductionButton.Enabled = false;
                sendProductionButton.BackColor = Color.FromArgb(64, 0, 0);
                return;
            }

            double elapsed = cycleTimeTimer.Elapsed.TotalSeconds;
            if (elapsed >= currentOrder.CycleTime)
            {
                sendProductionButton.Enabled = true;
                sendProductionButton.BackColor = Color.FromArgb(36, 36, 50);
            }
            else
            {
                sendProductionButton.Enabled = false;
                sendProductionButton.BackColor = Color.FromArgb(64, 0, 0);
            }
        }


        private async void listOrdersButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.orders = await this.req.GetOrdersAsync();
                Debug.WriteLine(JsonSerializer.Serialize(orders, this.jsonOptions));

                this.ordersCb.Items.Clear();

                this.ordersCb.DataSource = this.orders;
                this.ordersCb.DisplayMember = "order";
                this.ordersCb.ValueMember = "order";
                Generic.ShowSuccessBox("Ordens encontradas com sucesso!");
            }
            catch (Exception ex)
            {
                Generic.ShowErrorBox(ex.Message);
            }
        }

        private void setProductionOrder_Click(object sender, EventArgs e)
        {
            if (this.orders.Count == 0 || this.orders == null)
            {
                Generic.ShowErrorBox("Nenhuma ordem selecionada!");
                return;
            }

            string orderSelected = ordersCb.Text;
            this.currentOrder = this.orders.Find(i => i.Order == orderSelected) ?? null;

            if (this.currentOrder == null)
            {
                Generic.ShowErrorBox("Ordem selecionada é inválida. Tente novamente!");
                return;
            }

            this.orderSelectedLabel.Text = this.currentOrder.Order;
            this.productNameLabel.Text = this.currentOrder.ProductCode;
            this.quantityLabel.Text = this.currentOrder.Quantity.ToString();
            this.productImage.Load(this.currentOrder.Image);
            this.productImage.SizeMode = PictureBoxSizeMode.Zoom;
            this.materialsCb.DataSource = this.currentOrder.Materials;
            this.materialsCb.DisplayMember = "materialCode";
            this.materialsCb.ValueMember = "materialCode";
            this.cycleTimeTimer.Start();
            this.cycleCheckTimer.Start();
            Generic.ShowSuccessBox($"Ordem {this.currentOrder.Order} selecionada com sucesso!");

        }

        private void ResetForm()
        {
            this.quantityToSendInput.Text = "";
            this.orderSelectedLabel.Text = "-";
            this.materialsCb.DataSource = null;
            this.productNameLabel.Text = "-";
            this.quantityLabel.Text = "-";
            this.productImage.Image = null;
            this.cycleTimeTimer.Stop();
            this.cycleCheckTimer.Stop();
            this.currentOrder = null;
            this.sendProductionButton.Enabled = false;
            sendProductionButton.BackColor = Color.FromArgb(64, 0, 0);
        }

        private async void sendProductionButton_Click(object sender, EventArgs e)
        {

            if (this.currentOrder == null)
            {
                return;
            }

            double cycleTime = cycleTimeTimer.Elapsed.TotalSeconds;

            if (cycleTime < this.currentOrder.CycleTime)
            {
                return;
            }

            string quantityInputed = quantityToSendInput.Text;

            if (quantityInputed == "" || !int.TryParse(quantityInputed, out int quantity))
            {
                Generic.ShowErrorBox("Quantidade apontada é inválida!");
                return;
            }

            string material = materialsCb.Text;

            if (material == "")
            {
                Generic.ShowErrorBox("Material selecionado é inválido!");
                return;
            }

            try
            {
                DTOs.SetProductionReturnDto response = await this.req.SendProductionAsync(this.email, this.currentOrder, quantity, material, cycleTime);
                Debug.WriteLine(JsonSerializer.Serialize(response, this.jsonOptions));
                Generic.ShowSuccessBox($"Resultado: {response.Type}\r\nMensage: {response.Description}");
                this.ResetForm();
            }
            catch (Exception ex)
            {
                Generic.ShowErrorBox(ex.Message);
            }
        }

        private async void searchButton_Click(object sender, EventArgs e)
        {
            try
            {
                List<DTOs.ProductionDto> productions = await this.req.GetProductionAsync(emailToSearch.Text);
                Debug.WriteLine(JsonSerializer.Serialize(productions, this.jsonOptions));

                productionsGridView.DataSource = null;

                if (productions.Count == 0)
                {
                    Generic.ShowErrorBox("Nenhuma produção encontrada para este e-mail.");
                    return;
                }

                productionsGridView.DataSource = productions;


            }
            catch (Exception ex) 
            {
                Generic.ShowErrorBox(ex.Message);
            }
            finally 
            {
                productionsGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                productionsGridView.ScrollBars = ScrollBars.Both;
                productionsGridView.Refresh();
            }
            
        }
    }
}
