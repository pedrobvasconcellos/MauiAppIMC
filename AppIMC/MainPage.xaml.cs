namespace AppIMC
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            double peso = Convert.ToDouble(txt_peso.Text);
            double altura = Convert.ToDouble(txt_altura.Text);
            double imc = peso / (altura * altura);

            string msg = $"Seu IMC é: {imc:F2} \n";

            if (imc < 18.5)
            {
                msg += "Situação: Abaixo de peso";
            }
            else if (imc >= 18.5 && imc < 24.9)
            {
                msg += "Situação: Peso Médio";
            }
            else if (imc >= 25 && imc < 29.9)
            {
                msg += "Situação: Sobrepeso";
            }
            else
            {
                msg += "Situação: Obesidade";
            }

            DisplayAlert("Resultado:", msg, "OK");
        }
    }

}
