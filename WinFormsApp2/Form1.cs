namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Зчитуємо дані
                decimal amount = Convert.ToDecimal(textBoxAmount.Text);
                decimal rate = Convert.ToDecimal(textBoxRate.Text);

                if (amount <= 0 || rate <= 0)
                {
                    MessageBox.Show("Сума та курс мають бути більшими за нуль!", "Увага");
                    return;
                }

                // 2. Створюємо змінну базового абстрактного класу
                Currency currency;

                // 3. ПОЛІМОРФІЗМ: Вирішуємо, який саме об'єкт створити
                if (radioButtonUSD.Checked)
                {
                    currency = new Dollar(amount, rate);
                }
                else
                {
                    currency = new Euro(amount, rate);
                }

                // 4. Виводимо результат (викличеться метод потрібного класу)
                MessageBox.Show(currency.GetInfo(), "Результат конвертації");
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, введіть коректні числа (використовуйте кому для дробів).", "Помилка");
            }
        }

        private void textBoxAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != ','))
            {
                e.Handled = true;
            }
            if ((e.KeyChar == ',') && ((sender as TextBox).Text.IndexOf(',') > -1))
            {
                e.Handled = true;
            }
        }
    }
    // ==========================================
    // АБСТРАКТНИЙ БАЗОВИЙ КЛАС
    // ==========================================
    public abstract class Currency
    {
        public decimal Amount { get; set; }
        public decimal ExchangeRate { get; set; }

        // Конструктор базового класу
        public Currency(decimal amount, decimal exchangeRate)
        {
            Amount = amount;
            ExchangeRate = exchangeRate;
        }

        // Абстрактні методи (їх обов'язково треба реалізувати в спадкоємцях)
        public abstract decimal ConvertToBase();
        public abstract string GetInfo();
    }

    // ==========================================
    // ПОХІДНИЙ КЛАС: ДОЛАР
    // ==========================================
    public class Dollar : Currency
    {
        // Виклик конструктора базового класу через base
        public Dollar(decimal amount, decimal exchangeRate) : base(amount, exchangeRate) { }

        // Перевизначення методу конвертації
        public override decimal ConvertToBase()
        {
            return Amount * ExchangeRate;
        }

        // Перевизначення методу виводу
        public override string GetInfo()
        {
            return $"Валюта: Долар (USD)\nСума: {Amount} $\nКурс: {ExchangeRate}\n\nРазом: {ConvertToBase():F2} грн";
        }
    }

    // ==========================================
    // ПОХІДНИЙ КЛАС: ЄВРО
    // ==========================================
    public class Euro : Currency
    {
        public Euro(decimal amount, decimal exchangeRate) : base(amount, exchangeRate) { }

        public override decimal ConvertToBase()
        {
            return Amount * ExchangeRate;
        }

        public override string GetInfo()
        {
            return $"Валюта: Євро (EUR)\nСума: {Amount} €\nКурс: {ExchangeRate}\n\nРазом: {ConvertToBase():F2} грн";
        }
    }
}
