using Desktop_приложение_для_записи_на_прием_к_врачу.Models;

namespace Desktop_приложение_для_записи_на_прием_к_врачу
{
    public partial class Form1 : Form
    {
        private List<Patient> patients = new List<Patient>();
        private List<Doctor> doctors = new List<Doctor>();
        private List<Appointment> appointments = new List<Appointment>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DataStorage.Initialize();
            LoadData();
        }
        private void LoadData()
        {
            patients = DataStorage.LoadPatients();
            doctors = DataStorage.LoadDoctors();
            appointments = DataStorage.LoadAppointments();


            dataGridView1.DataSource = patients;
            dataGridView2.DataSource = doctors;
            dataGridView3.DataSource = appointments;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Добавить_Click(object sender, EventArgs e)
        {
            string fullName = Microsoft.VisualBasic.Interaction.InputBox("Введите ФИО пациента:", "Добавление пациента");
            if (string.IsNullOrEmpty(fullName)) return;

            string birthDate = Microsoft.VisualBasic.Interaction.InputBox("Введите дату рождения (гггг-мм-дд):", "Дата рождения");
            if (string.IsNullOrEmpty(birthDate)) return;

            string phone = Microsoft.VisualBasic.Interaction.InputBox("Введите телефон:", "Телефон");
            if (string.IsNullOrEmpty(phone)) return;

            string email = Microsoft.VisualBasic.Interaction.InputBox("Введите email:", "Email");
            if (string.IsNullOrEmpty(email)) return;

            Patient newPatient = new Patient
            {
                Id = patients.Count + 1,
                FullName = fullName,
                BirthDate = birthDate,
                Phone = phone,
                Email = email
            };

            patients.Add(newPatient);
            DataStorage.SavePatients(patients);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = patients;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                Patient selectedPatient = (Patient)dataGridView1.CurrentRow.DataBoundItem;
                string newFullName = Microsoft.VisualBasic.Interaction.InputBox("Введите ФИО:", "Редактирование", selectedPatient.FullName);
                if (string.IsNullOrEmpty(newFullName)) return;

                string newBirthDate = Microsoft.VisualBasic.Interaction.InputBox("Введите дату рождения:", "Редактирование", selectedPatient.BirthDate);
                if (string.IsNullOrEmpty(newBirthDate)) return;

                string newPhone = Microsoft.VisualBasic.Interaction.InputBox("Введите телефон:", "Редактирование", selectedPatient.Phone);
                if (string.IsNullOrEmpty(newPhone)) return;

                string newEmail = Microsoft.VisualBasic.Interaction.InputBox("Введите email:", "Редактирование", selectedPatient.Email);
                if (string.IsNullOrEmpty(newEmail)) return;
                selectedPatient.FullName = newFullName;
                selectedPatient.BirthDate = newBirthDate;
                selectedPatient.Phone = newPhone;
                selectedPatient.Email = newEmail;
                DataStorage.SavePatients(patients);
                dataGridView1.Refresh();

                MessageBox.Show("Данные пациента обновлены!");
            }
            else
            {
                MessageBox.Show("Выберите пациента для редактирования!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show(
                    "Вы уверены, что хотите удалить этого пациента?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Patient selectedPatient = (Patient)dataGridView1.CurrentRow.DataBoundItem;

                    patients.Remove(selectedPatient);
                    DataStorage.SavePatients(patients);
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = patients;

                    MessageBox.Show("Пациент удален!");
                }
            }
            else
            {
                MessageBox.Show("Выберите пациента для удаления!");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fullName = Microsoft.VisualBasic.Interaction.InputBox("Введите ФИО врача:", "Добавление врача");
            if (string.IsNullOrEmpty(fullName)) return;

            string specialization = Microsoft.VisualBasic.Interaction.InputBox("Введите специальность:", "Специальность");
            if (string.IsNullOrEmpty(specialization)) return;

            string office = Microsoft.VisualBasic.Interaction.InputBox("Введите номер кабинета:", "Кабинет");
            if (string.IsNullOrEmpty(office)) return;

            string schedule = Microsoft.VisualBasic.Interaction.InputBox("Введите расписание:", "Расписание");

            Doctor newDoctor = new Doctor
            {
                Id = doctors.Count + 1,
                FullName = fullName,
                Specialization = specialization,
                Office = office,
                Schedule = schedule
            };

            doctors.Add(newDoctor);
            DataStorage.SaveDoctors(doctors);
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = doctors;

            MessageBox.Show("Врач добавлен!");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow != null)
            {
                Doctor selectedDoctor = (Doctor)dataGridView2.CurrentRow.DataBoundItem;
                string newFullName = Microsoft.VisualBasic.Interaction.InputBox("Введите ФИО:", "Редактирование врача", selectedDoctor.FullName);
                if (string.IsNullOrEmpty(newFullName)) return;

                string newSpecialization = Microsoft.VisualBasic.Interaction.InputBox("Введите специальность:", "Редактирование", selectedDoctor.Specialization);
                if (string.IsNullOrEmpty(newSpecialization)) return;

                string newOffice = Microsoft.VisualBasic.Interaction.InputBox("Введите кабинет:", "Редактирование", selectedDoctor.Office);
                if (string.IsNullOrEmpty(newOffice)) return;

                string newSchedule = Microsoft.VisualBasic.Interaction.InputBox("Введите расписание:", "Редактирование", selectedDoctor.Schedule);

                selectedDoctor.FullName = newFullName;
                selectedDoctor.Specialization = newSpecialization;
                selectedDoctor.Office = newOffice;
                selectedDoctor.Schedule = newSchedule;

                DataStorage.SaveDoctors(doctors);
                dataGridView2.Refresh();

                MessageBox.Show("Данные врача обновлены!");
            }
            else
            {
                MessageBox.Show("Выберите врача для редактирования!");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show(
                    "Вы уверены, что хотите удалить этого врача?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Doctor selectedDoctor = (Doctor)dataGridView2.CurrentRow.DataBoundItem;

                    doctors.Remove(selectedDoctor);

                    DataStorage.SaveDoctors(doctors);

                    dataGridView2.DataSource = null;
                    dataGridView2.DataSource = doctors;

                    MessageBox.Show("Врач удален!");
                }
            }
            else
            {
                MessageBox.Show("Выберите врача для удаления!");
            }
        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (doctors.Count == 0 || patients.Count == 0)
            {
                MessageBox.Show("Сначала добавьте врачей и пациентов!");
                return;
            }


            string doctorList = "Выберите врача:\n";
            for (int i = 0; i < doctors.Count; i++)
            {
                doctorList += $"{i + 1}. {doctors[i].FullName} ({doctors[i].Specialization})\n";
            }

            string doctorChoice = Microsoft.VisualBasic.Interaction.InputBox(doctorList, "Выбор врача");
            if (!int.TryParse(doctorChoice, out int doctorIndex) || doctorIndex < 1 || doctorIndex > doctors.Count)
                return;


            string patientList = "Выберите пациента:\n";
            for (int i = 0; i < patients.Count; i++)
            {
                patientList += $"{i + 1}. {patients[i].FullName}\n";
            }

            string patientChoice = Microsoft.VisualBasic.Interaction.InputBox(patientList, "Выбор пациента");
            if (!int.TryParse(patientChoice, out int patientIndex) || patientIndex < 1 || patientIndex > patients.Count)
                return;


            string date = Microsoft.VisualBasic.Interaction.InputBox("Введите дату (гггг-мм-дд):", "Дата приема");
            if (string.IsNullOrEmpty(date)) return;

            string time = Microsoft.VisualBasic.Interaction.InputBox("Введите время (чч:мм):", "Время приема");
            if (string.IsNullOrEmpty(time)) return;


            bool isTimeSlotTaken = appointments.Any(a =>
                a.DoctorId == doctors[doctorIndex - 1].Id &&
                a.Date == date &&
                a.Time == time);

            if (isTimeSlotTaken)
            {
                MessageBox.Show("Это время уже занято у выбранного врача!");
                return;
            }


            Appointment newAppointment = new Appointment
            {
                Id = appointments.Count + 1,
                DoctorId = doctors[doctorIndex - 1].Id,
                PatientId = patients[patientIndex - 1].Id,
                Date = date,
                Time = time
            };

            appointments.Add(newAppointment);
            DataStorage.SaveAppointments(appointments);
            dataGridView3.DataSource = null;
            dataGridView3.DataSource = appointments;

            MessageBox.Show("Запись добавлена!");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (dataGridView3.CurrentRow != null)
            {
                Appointment selectedAppointment = (Appointment)dataGridView3.CurrentRow.DataBoundItem;

                Doctor currentDoctor = doctors.FirstOrDefault(d => d.Id == selectedAppointment.DoctorId);
                Patient currentPatient = patients.FirstOrDefault(p => p.Id == selectedAppointment.PatientId);

                string doctorList = "Выберите врача:\n";
                for (int i = 0; i < doctors.Count; i++)
                {
                    string currentMark = (doctors[i].Id == selectedAppointment.DoctorId) ? " ← текущий" : "";
                    doctorList += $"{i + 1}. {doctors[i].FullName} ({doctors[i].Specialization}){currentMark}\n";
                }

                string doctorChoice = Microsoft.VisualBasic.Interaction.InputBox(doctorList, "Выбор врача", (doctors.IndexOf(currentDoctor) + 1).ToString());
                if (!int.TryParse(doctorChoice, out int doctorIndex) || doctorIndex < 1 || doctorIndex > doctors.Count)
                    return;

                string patientList = "Выберите пациента:\n";
                for (int i = 0; i < patients.Count; i++)
                {
                    string currentMark = (patients[i].Id == selectedAppointment.PatientId) ? " ← текущий" : "";
                    patientList += $"{i + 1}. {patients[i].FullName}{currentMark}\n";
                }

                string patientChoice = Microsoft.VisualBasic.Interaction.InputBox(patientList, "Выбор пациента", (patients.IndexOf(currentPatient) + 1).ToString());
                if (!int.TryParse(patientChoice, out int patientIndex) || patientIndex < 1 || patientIndex > patients.Count)
                    return;

                string newDate = Microsoft.VisualBasic.Interaction.InputBox("Введите дату (гггг-мм-дд):", "Дата приема", selectedAppointment.Date);
                if (string.IsNullOrEmpty(newDate)) return;

                string newTime = Microsoft.VisualBasic.Interaction.InputBox("Введите время (чч:мм):", "Время приема", selectedAppointment.Time);
                if (string.IsNullOrEmpty(newTime)) return;

                bool isTimeSlotTaken = appointments.Any(a =>
                    a.Id != selectedAppointment.Id &&
                    a.DoctorId == doctors[doctorIndex - 1].Id &&
                    a.Date == newDate &&
                    a.Time == newTime);

                if (isTimeSlotTaken)
                {
                    MessageBox.Show("Это время уже занято у выбранного врача!");
                    return;
                }

                selectedAppointment.DoctorId = doctors[doctorIndex - 1].Id;
                selectedAppointment.PatientId = patients[patientIndex - 1].Id;
                selectedAppointment.Date = newDate;
                selectedAppointment.Time = newTime;

                DataStorage.SaveAppointments(appointments);
                dataGridView3.Refresh();

                MessageBox.Show("Запись обновлена!");
            }
            else
            {
                MessageBox.Show("Выберите запись для редактирования!");
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (dataGridView3.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show(
                    "Вы уверены, что хотите удалить эту запись?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Appointment selectedAppointment = (Appointment)dataGridView3.CurrentRow.DataBoundItem;

                    appointments.Remove(selectedAppointment);

                    DataStorage.SaveAppointments(appointments);

                    dataGridView3.DataSource = null;
                    dataGridView3.DataSource = appointments;

                    MessageBox.Show("Запись удалена!");
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для удаления!");
            }
        }
    }
}

   