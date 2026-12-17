using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Management;
using System.Management.Instrumentation;
using System.Collections;
using System.Runtime.Remoting.Contexts;
using System.Data.SQLite;
using System.Data.SqlClient;

namespace PCSUGGESTER
{
    public partial class mainpage : Form
    {
        public mainpage()
        {
            InitializeComponent();
        }

        private void mainpage_Load(object sender, EventArgs e)
        {
            Graphics.Text = string.Empty;
            cpu.Text = string.Empty;
            ram.Text = string.Empty;
            ManagementObjectSearcher graphicsCardSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_VideoController");
            foreach (ManagementObject obj in graphicsCardSearcher.Get())
            {
                Graphics.Text = "Graphics Card :\n" + obj["Name"];
            }

            // Get CPU information
            ManagementObjectSearcher cpuSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_Processor");
            foreach (ManagementObject obj in cpuSearcher.Get())
            {
                cpu.Text = "CPU :\n" + obj["Name"];
            }

            // Get RAM information
            ManagementObjectSearcher ramSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMemory");
            long totalRam = 0;
            foreach (ManagementObject obj in ramSearcher.Get())
            {
                totalRam += Convert.ToInt64(obj["Capacity"]);
            }
            ram.Text = "RAM: \nGB" + Math.Round(Convert.ToDouble(totalRam) / 1024 / 1024 / 1024, 2);

            // Get storage information
            ManagementObjectSearcher storageSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_LogicalDisk WHERE DriveType=3");
            foreach (ManagementObject obj in storageSearcher.Get())
            {
                storage.Text += "\nDrive: GB free " + obj["Name"] + Math.Round(Convert.ToDouble(obj["FreeSpace"]) / 1024 / 1024 / 1024, 2);
            }

            // Get OS information
            ManagementObjectSearcher osSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem");
            foreach (ManagementObject obj in osSearcher.Get())
            {
                Console.WriteLine("OS: {0} {1}", obj["Caption"], obj["OSArchitecture"]);
            }
        }

        private void Calculate_Click(object sender, EventArgs e)
        {
            List<string> applist = new List<string>();
            // The GPU and CPU tables are ordered from fastest to slowest,
            // so the most demanding requirement is the one with the lowest ID.
            long bestgpuid = long.MaxValue;
            long bestcpuid = long.MaxValue;
            string gpuname = null;
            string cpuname = null;
            int ramcap = 0;
            foreach (object itemChecked in Programs.CheckedItems)
            {
                applist.Add(itemChecked.ToString());
            }
            foreach (object itemChecked in games.CheckedItems)
            {
                applist.Add(itemChecked.ToString());
            }
            if (applist.Count == 0)
            {
                MessageBox.Show("Select at least one program or game first.");
                return;
            }

            List<string> unknown = new List<string>();
            connect.connection.Open();
            try
            {
                foreach (var app in applist)
                {
                    string sql = "select a.GPU, a.CPU, a.RAM, g.ID as GPUID, c.ID as CPUID from APPS a " +
                                 "left join GPU g on g.CardName = a.GPU " +
                                 "left join CPU c on c.CPUNAME = a.CPU " +
                                 "where a.APPNAME = @app";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, connect.connection))
                    {
                        cmd.Parameters.AddWithValue("@app", app);
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                unknown.Add(app);
                                continue;
                            }
                            if (reader["GPUID"] != DBNull.Value && Convert.ToInt64(reader["GPUID"]) < bestgpuid)
                            {
                                bestgpuid = Convert.ToInt64(reader["GPUID"]);
                                gpuname = reader["GPU"].ToString();
                            }
                            if (reader["CPUID"] != DBNull.Value && Convert.ToInt64(reader["CPUID"]) < bestcpuid)
                            {
                                bestcpuid = Convert.ToInt64(reader["CPUID"]);
                                cpuname = reader["CPU"].ToString();
                            }
                            int appram;
                            if (int.TryParse(reader["RAM"].ToString(), out appram) && appram > ramcap)
                            {
                                ramcap = appram;
                            }
                        }
                    }
                }
            }
            finally
            {
                connect.connection.Close();
            }

            string result = string.Empty;
            if (gpuname != null) result += "Graphics Card : " + gpuname + "\n";
            if (cpuname != null) result += "CPU : " + cpuname + "\n";
            if (ramcap > 0) result += "RAM : " + ramcap + " GB\n";
            if (unknown.Count > 0) result += "\nNo requirements stored for: " + string.Join(", ", unknown);
            MessageBox.Show(result, "Suggested PC");

        }
    }
}
