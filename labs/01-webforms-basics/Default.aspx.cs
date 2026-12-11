using System;
using System.Data;

namespace WebFormsDemo
{
    public partial class _Default : System.Web.UI.Page
    {
        // ---------- Часть 3. Жизненный цикл (шаг 6) ----------

        protected void Page_Init(object sender, EventArgs e)
        {
            litLog.Text += "Init<br/>";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            litLog.Text += "Load<br/>";

            // Привязываем GridView только при первой загрузке (не на постбеке),
            // иначе данные будут перезатираться и ViewState потеряет смысл сравнения.
            if (!IsPostBack)
            {
                BindDemoGrid();
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            litLog.Text += "PreRender<br/>";
        }

        protected void Page_Unload(object sender, EventArgs e)
        {
            // На экран вывести уже нельзя — страница уже отдана клиенту.
            // Событие фиксируется, например, в файл логов на сервере.
        }

        // ---------- Часть 2. Форма приветствия (шаг 4) ----------

        protected void btnOk_Click(object sender, EventArgs e)
        {
            lblResult.Text = "Привет, " + txtName.Text + "!";
        }

        // ---------- Часть 4. Продвинутый уровень (шаг 9) ----------

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Text = string.Empty;
            lblResult.Text = string.Empty;
        }

        // ---------- Часть 4. Мини-калькулятор (шаг 10) ----------

        protected void btnCalc_Click(object sender, EventArgs e)
        {
            try
            {
                double a = double.Parse(txtA.Text);
                double b = double.Parse(txtB.Text);
                double result;

                switch (ddlOp.SelectedValue)
                {
                    case "+":
                        result = a + b;
                        break;
                    case "-":
                        result = a - b;
                        break;
                    case "*":
                        result = a * b;
                        break;
                    case "/":
                        if (b == 0)
                        {
                            throw new DivideByZeroException();
                        }
                        result = a / b;
                        break;
                    default:
                        throw new InvalidOperationException("Неизвестная операция");
                }

                lblCalcResult.Text = "Результат: " + result;
            }
            catch (DivideByZeroException)
            {
                lblCalcResult.Text = "Ошибка: деление на ноль недопустимо.";
            }
            catch (FormatException)
            {
                lblCalcResult.Text = "Ошибка: введите корректные числа.";
            }
            catch (Exception ex)
            {
                lblCalcResult.Text = "Ошибка: " + ex.Message;
            }
        }

        // ---------- Вспомогательные методы ----------

        private void BindDemoGrid()
        {
            // Шаг 8: таблица из нескольких строк — чтобы сравнить размер __VIEWSTATE
            // до и после появления GridView на странице.
            DataTable dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Name", typeof(string));

            dt.Rows.Add(1, "Первая запись");
            dt.Rows.Add(2, "Вторая запись");
            dt.Rows.Add(3, "Третья запись");

            gvDemo.DataSource = dt;
            gvDemo.DataBind();
        }
    }
}
