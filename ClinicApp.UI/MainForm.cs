using System;
using System.Configuration;
using System.Globalization;
using System.Windows.Forms;
using ClinicApp.Data;

namespace ClinicApp.UI
{
    // Formada SQL kodu yoxdur: bütün əməliyyatlar IDoctorRepository vasitəsilə gedir.
    public partial class MainForm : Form
    {
        private IDoctorRepository _repository;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                // Serveri tapır, ClinicDB yoxdursa yaradır və connection string qaytarır
                string server = ConfigurationManager.AppSettings["Server"];
                string connectionString = DatabaseInitializer.EnsureDatabase(server);
                _repository = new DoctorRepository(connectionString);

                LoadSpecialties();
                LoadDoctors();
                ClearInputs();
            }
            catch (Exception ex)
            {
                SetButtonsEnabled(false);
                ShowError("Verilənlər bazasına qoşulmaq mümkün olmadı.\n\n" + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void SetButtonsEnabled(bool enabled)
        {
            btnAdd.Enabled = enabled;
            btnUpdate.Enabled = enabled;
            btnDelete.Enabled = enabled;
        }

        // ---------- Yükləmə ----------

        private void LoadSpecialties()
        {
            cmbSpecialty.DataSource = _repository.GetSpecialties();
            cmbSpecialty.DisplayMember = "Name";
            cmbSpecialty.ValueMember = "SpecialtyId";
            cmbSpecialty.SelectedIndex = -1;
        }

        private void LoadDoctors()
        {
            dgvDoctors.DataSource = null;
            dgvDoctors.DataSource = _repository.GetAll();

            // Gizli sütunlar
            dgvDoctors.Columns["DoctorId"].Visible = false;
            dgvDoctors.Columns["SpecialtyId"].Visible = false;

            // Başlıqlar
            dgvDoctors.Columns["FullName"].HeaderText = "Ad, soyad";
            dgvDoctors.Columns["Fee"].HeaderText = "Qonorar";
            dgvDoctors.Columns["Experience"].HeaderText = "Təcrübə (il)";
            dgvDoctors.Columns["SpecialtyName"].HeaderText = "İxtisas";
            dgvDoctors.Columns["Fee"].DefaultCellStyle.Format = "N2";

            dgvDoctors.ClearSelection();
        }

        // ---------- Yoxlama ----------

        private bool TryReadInput(out string fullName, out decimal fee, out int experience)
        {
            fullName = txtFullName.Text.Trim();
            fee = 0;
            experience = 0;

            if (fullName.Length == 0 ||
                txtFee.Text.Trim().Length == 0 ||
                txtExperience.Text.Trim().Length == 0)
            {
                ShowWarning("Bütün sahələri doldurun.");
                return false;
            }

            // Həm "45.5", həm də "45,5" yazılışını qəbul edirik
            string feeText = txtFee.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(feeText, NumberStyles.Number, CultureInfo.InvariantCulture, out fee))
            {
                ShowWarning("Qonorar ədəd olmalıdır.");
                txtFee.Focus();
                return false;
            }

            if (fee <= 0)
            {
                ShowWarning("Qonorar 0-dan böyük olmalıdır.");
                txtFee.Focus();
                return false;
            }

            if (!int.TryParse(txtExperience.Text.Trim(), out experience) || experience < 0)
            {
                ShowWarning("Təcrübə 0 və ya müsbət tam ədəd olmalıdır.");
                txtExperience.Focus();
                return false;
            }

            return true;
        }

        private Doctor GetSelectedDoctor()
        {
            if (dgvDoctors.CurrentRow == null || !dgvDoctors.CurrentRow.Selected)
                return null;

            return dgvDoctors.CurrentRow.DataBoundItem as Doctor;
        }

        // ---------- Düymələr ----------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string fullName;
            decimal fee;
            int experience;

            if (!TryReadInput(out fullName, out fee, out experience))
                return;

            if (cmbSpecialty.SelectedValue == null)
            {
                ShowWarning("İxtisas seçin.");
                return;
            }

            var doctor = new Doctor
            {
                FullName = fullName,
                Fee = fee,
                Experience = experience,
                SpecialtyId = (int)cmbSpecialty.SelectedValue
            };

            try
            {
                _repository.Add(doctor);
                LoadDoctors();
                ClearInputs();
                ShowInfo("Həkim uğurla əlavə edildi.");
            }
            catch (Exception ex)
            {
                ShowError("Əlavə edərkən xəta baş verdi:\n" + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Doctor selected = GetSelectedDoctor();
            if (selected == null)
            {
                ShowWarning("Yeniləmək üçün siyahıdan həkim seçin.");
                return;
            }

            string fullName;
            decimal fee;
            int experience;

            if (!TryReadInput(out fullName, out fee, out experience))
                return;

            selected.FullName = fullName;
            selected.Fee = fee;
            selected.Experience = experience;

            try
            {
                _repository.Update(selected);
                LoadDoctors();
                ClearInputs();
                ShowInfo("Həkimin məlumatı yeniləndi.");
            }
            catch (Exception ex)
            {
                ShowError("Yeniləyərkən xəta baş verdi:\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Doctor selected = GetSelectedDoctor();
            if (selected == null)
            {
                ShowWarning("Silmək üçün siyahıdan həkim seçin.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "\"" + selected.FullName + "\" silinsin?",
                "Təsdiq",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                _repository.Delete(selected.DoctorId);
                LoadDoctors();
                ClearInputs();
                ShowInfo("Həkim silindi.");
            }
            catch (Exception ex)
            {
                ShowError("Silərkən xəta baş verdi:\n" + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
            dgvDoctors.ClearSelection();
        }

        // Sətir seçiləndə məlumatlar sahələrə doldurulur
        private void dgvDoctors_SelectionChanged(object sender, EventArgs e)
        {
            Doctor selected = GetSelectedDoctor();
            if (selected == null)
                return;

            txtFullName.Text = selected.FullName;
            txtFee.Text = selected.Fee.ToString("0.00", CultureInfo.InvariantCulture);
            txtExperience.Text = selected.Experience.ToString();
            cmbSpecialty.SelectedValue = selected.SpecialtyId;
        }

        // ---------- Köməkçi metodlar ----------

        private void ClearInputs()
        {
            txtFullName.Clear();
            txtFee.Clear();
            txtExperience.Clear();
            cmbSpecialty.SelectedIndex = -1;
        }

        private static void ShowWarning(string text)
        {
            MessageBox.Show(text, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void ShowInfo(string text)
        {
            MessageBox.Show(text, "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void ShowError(string text)
        {
            MessageBox.Show(text, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
