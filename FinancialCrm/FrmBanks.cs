using FinancialCrm.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace FinancialCrm
{
    public partial class FrmBanks : Form
    {
        public FrmBanks()
        {
            InitializeComponent();
        }

        FinancialCrmDbEntities1 db = new FinancialCrmDbEntities1();

        private void FrmBanks_Load(object sender, EventArgs e)
        {
            //Banka Bakiyeleri
            var ziraatBankBalance = db.Banks.Where(x => x.BankTitle == "Ziraat Bankası").Select(y => y.BankBalance).FirstOrDefault();
            var vakifBankBalance = db.Banks.Where(x => x.BankTitle == "Vakıfbank").Select(y => y.BankBalance).FirstOrDefault();
            var isBankasiBalance = db.Banks.Where(x => x.BankTitle == "İş Bankası").Select(y => y.BankBalance).FirstOrDefault();

            lblZiraatBankBalance.Text = ziraatBankBalance.ToString() + " ₺";
            lblVakifBankBalance.Text = vakifBankBalance.ToString() + " ₺";
            lblIsBankBalance.Text = isBankasiBalance.ToString() + " ₺";

            //Banka Hareketleri
            //var bankProcess1 = db.BankProcesses.OrderByDescending(x => x.BankProcessId).Take(1).FirstOrDefault();
            //lblBankProcess1.Text = $"{bankProcess1.Description} - {bankProcess1.Amount} ₺ - {bankProcess1.ProcessDate:dd.MM.yyyy}";

            //var bankProcess2 = db.BankProcesses.OrderByDescending(x => x.BankProcessId).Take(2).Skip(1).FirstOrDefault();
            //lblBankProcess2.Text = $"{bankProcess2.Description} - {bankProcess2.Amount} ₺ - {bankProcess2.ProcessDate:dd.MM.yyyy}";

            //var bankProcess3 = db.BankProcesses.OrderByDescending(x => x.BankProcessId).Take(3).Skip(2).FirstOrDefault();
            //lblBankProcess3.Text = $"{bankProcess3.Description} - {bankProcess3.Amount} ₺ - {bankProcess3.ProcessDate:dd.MM.yyyy}";

            //var bankProcess4 = db.BankProcesses.OrderByDescending(x => x.BankProcessId).Take(4).Skip(3).FirstOrDefault();
            //lblBankProcess4.Text = $"{bankProcess4.Description} - {bankProcess4.Amount} ₺ - {bankProcess4.ProcessDate:dd.MM.yyyy}";

            //var bankProcess5 = db.BankProcesses.OrderByDescending(x => x.BankProcessId).Take(5).Skip(4).FirstOrDefault();
            //lblBankProcess5.Text = $"{bankProcess5.Description} - {bankProcess5.Amount} ₺ - {bankProcess5.ProcessDate:dd.MM.yyyy}";

            //Banka Hareketleri v2
            var bankProcesses = db.BankProcesses.OrderByDescending(x => x.BankProcessId).Take(5).ToList();

            Label[] labels = { lblBankProcess1, lblBankProcess2, lblBankProcess3, lblBankProcess4, lblBankProcess5 };

            for (int i = 0; i < bankProcesses.Count; i++)
            {
                labels[i].Text =
                    $"{bankProcesses[i].Description} - {bankProcesses[i].Amount} ₺ - {bankProcesses[i].ProcessDate:dd.MM.yyyy}";
            }
        }

        private void btnBillForm_Click(object sender, EventArgs e)
        {
            FrmBilling frm = new FrmBilling();
            frm.Show();
            this.Hide();
        }

        private void frmDashboard_Click(object sender, EventArgs e)
        {
            FrmDashboard frm = new FrmDashboard();
            frm.Show();
            this.Hide();
        }
    }
}
