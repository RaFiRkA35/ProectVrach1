using Desktop_приложение_для_записи_на_прием_к_врачу.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

public static class DataStorage
{
    private static string dataFolder = Path.Combine(Directory.GetCurrentDirectory(), "Data");
    private static string patientsFile = Path.Combine(dataFolder, "patients.json");
    private static string doctorsFile = Path.Combine(dataFolder, "doctors.json");
    private static string appointmentsFile = Path.Combine(dataFolder, "appointments.json");
    public static void Initialize()
    {
        if (!Directory.Exists(dataFolder))
            Directory.CreateDirectory(dataFolder);
        if (!File.Exists(patientsFile)) File.WriteAllText(patientsFile, "[]");
        if (!File.Exists(doctorsFile)) File.WriteAllText(doctorsFile, "[]");
        if (!File.Exists(appointmentsFile)) File.WriteAllText(appointmentsFile, "[]");
    }
    public static List<Patient> LoadPatients()
    {
        string json = File.ReadAllText(patientsFile);
        return JsonSerializer.Deserialize<List<Patient>>(json) ?? new List<Patient>();
    }

    public static List<Doctor> LoadDoctors()
    {
        string json = File.ReadAllText(doctorsFile);
        return JsonSerializer.Deserialize<List<Doctor>>(json) ?? new List<Doctor>();
    }

    public static List<Appointment> LoadAppointments()
    {
        string json = File.ReadAllText(appointmentsFile);
        return JsonSerializer.Deserialize<List<Appointment>>(json) ?? new List<Appointment>();
    }
    public static void SavePatients(List<Patient> patients)
    {
        string json = JsonSerializer.Serialize(patients, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(patientsFile, json);
    }

    public static void SaveDoctors(List<Doctor> doctors)
    {
        string json = JsonSerializer.Serialize(doctors, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(doctorsFile, json);
    }

    public static void SaveAppointments(List<Appointment> appointments)
    {
        string json = JsonSerializer.Serialize(appointments, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(appointmentsFile, json);
    }
}