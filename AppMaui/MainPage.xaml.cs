namespace AppMaui
{
    public partial class MainPage : ContentPage
    {
        double currentValue = 0;
        double storedValue = 0;
        string currentOperator = string.Empty;
        bool isNewEntry = true;
        public MainPage()
        {
            InitializeComponent();
        }
        // NÚMEROS
        void OnNumberClicked(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            string number = button.Text;

            if (isNewEntry)
            {
                Display.Text = number;
                isNewEntry = false;
            }
            else
            {
                Display.Text += number;
            }
        }

        // OPERADORES
        void OnOperatorClicked(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            storedValue = double.Parse(Display.Text);
            currentOperator = button.Text;
            isNewEntry = true;
        }

        // IGUAL
        void OnEqualsClicked(object sender, EventArgs e)
        {
            currentValue = double.Parse(Display.Text);
            double result = 0;

            switch (currentOperator)
            {
                case "+":
                    result = storedValue + currentValue;
                    break;
                case "−":
                    result = storedValue - currentValue;
                    break;
                case "×":
                    result = storedValue * currentValue;
                    break;
                case "÷":
                    result = currentValue != 0 ? storedValue / currentValue : 0;
                    break;
            }

            Display.Text = result.ToString();
            isNewEntry = true;
        }

        // LIMPIAR
        void OnClearClicked(object sender, EventArgs e)
        {
            Display.Text = "0";
            storedValue = 0;
            currentValue = 0;
            currentOperator = string.Empty;
            isNewEntry = true;
        }
    }
}
