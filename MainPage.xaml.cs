namespace alejandrotineo
{
    public partial class MainPage : ContentPage
    {

        private bool bombilloEncendido = false;
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnBotonClicked_Switch(object sender, EventArgs e)
        {
            bombilloEncendido = !bombilloEncendido;
            

         
          if (bombilloEncendido)
            {
                bombilloImage.Source = "encendido.png";
                btnAccion.Text = "Apagar";

            }
            else
            {
                bombilloImage.Source = "apagado.png";
                btnAccion.Text = "Encender";


            }


        }
    }
}