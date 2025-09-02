namespace MauiAppMeuCombustivel
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                double etanol = Convert.ToDouble(txt_etanol.Text);
                double gasolina = Convert.ToDouble(txt_gasolina.Text);
                double resultado = etanol / gasolina;
                string msg = "";
                if (resultado >= 0.7)
                {
                    msg = "Melhor utilizar Gasolina";
                }
                else
                {
                    msg = "Melhor utilizar Álcool";
                }
                DisplayAlert("Resultado", msg, "OK");
            }
            catch (Exception)
            {
                DisplayAlert("Atenção", "Por favor, insira valores válidos para os preços.", "OK");
            }
        }
    }
}
