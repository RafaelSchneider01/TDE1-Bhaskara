namespace BhaskaraApp
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCalcularClicked(object? sender, EventArgs e)
        {
            if (!double.TryParse(EntryA.Text, out double a) ||
                !double.TryParse(EntryB.Text, out double b) ||
                !double.TryParse(EntryC.Text, out double c))
            {
                await DisplayAlertAsync("Entrada Inválida", "Por favor, digite valores numéricos válidos para A, B e C.", "OK");
                return;
            }

            if (a == 0)
            {
                await DisplayAlertAsync("Atenção", "O coeficiente 'A' não pode ser igual a zero.", "OK");
                return;
            }

            double delta = (b * b) - (4 * a * c);
            LabelDelta.Text = $"Δ = {delta:F2}";

            if (delta < 0)
            {
                LabelResultado.Text = "A equação não possui raízes reais.";
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                LabelResultado.Text = $"A equação possui apenas uma raiz real:\nX = {x:F2}";
            }
            else
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                LabelResultado.Text = $"A equação possui duas raízes reais:\nX1 = {x1:F2}\nX2 = {x2:F2}";
            }
        }

    }
}
