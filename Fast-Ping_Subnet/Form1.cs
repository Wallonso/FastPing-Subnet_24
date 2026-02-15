/*
 * Turbo Ping your local subnet
 * Author: wallonso
 * Licence: free
 * 
 * based on the idea of M$
 * https://learn.microsoft.com/en-us/dotnet/api/system.net.networkinformation.ping.sendasync?view=net-10.0
 * 
 * but a bit more improved with a GUI
 * Simply check the machines that are online in your net (subnetmask 24 and above)
 * (or any other ...)
 * 
 */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fast_Ping_Subnet24
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        class IPResult
        {
            internal IPResult(string IPAddress)
            {
                this.IP = IPAddress;
            }
            internal string IP;
            internal string HostName;
            internal System.Net.NetworkInformation.PingReply Reply;
        }

        List<IPResult> PingResults;// = new List<IPResult>();
        int PingsDone = 0;
        int PingsToDo = 0;

        bool bCheckHostNameOnSuccess;
        bool bHideUnreachableHosts;
        private void btn_Ping_Click(object sender, EventArgs e)
        {
            LV_results.Items.Clear();
            AutosizeLV();
            bCheckHostNameOnSuccess = chk_HostName.Checked;
            bHideUnreachableHosts = chk_HideUnreachables.Checked;
            PingsDone = 0;
            List<ListViewItem> Items = new List<ListViewItem>();
            PingResults = new List<IPResult>();
            PingsToDo = 0;
            int nStart = Convert.ToInt32(txt_From.Text);
            

            int nEnd = Convert.ToInt32(txt_To.Text);
            if(nStart>nEnd)
            {
                (nStart, nEnd) = (nEnd, nStart);
            }
            if (nStart <= 0) nStart = 1;
            if (nEnd > 255) nEnd = 255;
            //Feel free to extend the logic for other subnetmasks
            string NetBase = txt_NetWork.Text;
            string[] sx = NetBase.Split('.');
            if(sx.Length <3)
            {
                MessageBox.Show(this, "this easy thing is only designed for /24++ networks", "Sorry", MessageBoxButtons.OK);
                return;
            }
            if(!NetBase.EndsWith("."))
                NetBase=".";

            btn_Ping.Enabled = false;
            for (int n=nStart; n<= nEnd; n++)
            {
                PingsToDo += 1;
                PingResults.Add(new IPResult("192.168.2." + n));
            }

            //for (int n = 0; n < PingsToDo; n++)
            //    RunPing(n);
            Parallel.For(0, PingsToDo, n => RunPing(n));

        }

        /// <summary>
        /// The UserState-Object for Ping Async Call
        /// </summary>
        class WaiterObjectWithInfo
        {
            internal WaiterObjectWithInfo(string IP)
            {
                IPAddress = IP;
            }
            internal string IPAddress;
            internal AutoResetEvent waiter = new AutoResetEvent(false);
        }

        void RunPing(int Index)
        {
            System.Net.NetworkInformation.Ping png = new System.Net.NetworkInformation.Ping();
            //AutoResetEvent waiter = new AutoResetEvent(false);
            WaiterObjectWithInfo waiter= new WaiterObjectWithInfo(PingResults[Index].IP);

            png.PingCompleted += PingCompletedCallback;
            // Create a buffer of 32 bytes of data to be transmitted.
            string data = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
            byte[] buffer = Encoding.ASCII.GetBytes(data);
            // Set options for transmission:
            // The data can go through 64 gateways or routers
            // before it is destroyed, and the data packet
            // cannot be fragmented.
            PingOptions options = new PingOptions(64, true);
            png.SendAsync(PingResults[Index].IP, 250, buffer, options, waiter);
        }


        delegate void DEL_SHowResults();

        private void AutosizeLV()
        {
            for (int n = 0; n < LV_results.Columns.Count; n++)
                LV_results.Columns[n].Width = -2;
        }



        void Add_LV_Item( IPResult result)
        {
            Add_LV_Item(result.IP, result.HostName, result.Reply);
        }
        void Add_LV_Item(string IP, string Host, System.Net.NetworkInformation.PingReply Reply)
        {
            ListViewItem lvi = new ListViewItem(IP);
            if(Reply.Status==IPStatus.Success)
                lvi.SubItems.Add(Reply.RoundtripTime.ToString());//Result
            else
                lvi.SubItems.Add("");//null
            lvi.SubItems.Add(Host);//HostName
            lvi.SubItems.Add("");//Dummy
            LV_results.Items.Add(lvi);
        }

        private void ShowResults()
        {
            if (LV_results.InvokeRequired)
            {
                LV_results.Invoke(new DEL_SHowResults(ShowResults));

                return;
            }

            for(int n= 0; n< PingResults.Count;n++)
            {

                if (PingResults[n].Reply != null && PingResults[n].Reply.Status==IPStatus.Success)
                {
                    Add_LV_Item(PingResults[n]);
                }
                else
                {
                    if (!bHideUnreachableHosts) Add_LV_Item(PingResults[n]);
                }
            }
            AutosizeLV();
            btn_Ping.Enabled = true;
        }

        private  void PingCompletedCallback(object sender, PingCompletedEventArgs e)
        {
            // UserToken is the AutoResetEvent object that the main thread
            // is waiting for.
            WaiterObjectWithInfo Waiter = (WaiterObjectWithInfo)e.UserState;
            
            // If the operation was canceled, display a message to the user.
            if (e.Cancelled)
            {
                Console.WriteLine("Ping canceled.");

                // Let the main thread resume.
                //... i want the info
                //Waiter.waiter.Set();
            }

            // If an error occurred, display the exception to the user.
            if (e.Error != null)
            {
                Console.WriteLine("Ping failed:");
                Console.WriteLine(e.Error.ToString());

                // Let the main thread resume.
                //... i want the info
                //Waiter.waiter.Set();
            }

            //On Success: IP address is given back, else IP is 0.0.0.03
            //... so I extended the Waiter-object
            int ix = PingResults.FindIndex(X => X.IP == Waiter.IPAddress);
            if (ix != -1)
            {
                PingResults[ix].Reply = e.Reply;
                if (e.Reply.Status==IPStatus.Success)
                try
                {
                        if(bCheckHostNameOnSuccess)
                            PingResults[ix].HostName = System.Net.Dns.GetHostEntry(PingResults[ix].IP).HostName;
                }
                catch { }
            }
            

            PingsDone += 1;
            // Let the main thread resume.
            Waiter.waiter.Set();
            
            if(PingsDone >= PingsToDo)
            {
                ShowResults();
            }

        }

    }
}
