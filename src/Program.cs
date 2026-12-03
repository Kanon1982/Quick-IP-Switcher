using System;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;

namespace QuickIpSwitcher
{
    internal static class Program
    {
        private const string MutexName = "Local\\QuickIpSwitcher.SingleInstance";

        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

#if !UI_SMOKE_TEST
            if (!IsElevated())
            {
                MessageBox.Show(
                    "Quick IP Switcher 需要管理员权限才能修改网络设置。\r\n\r\n请右键单击程序，选择“以管理员身份运行”。",
                    "需要管理员权限",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
#endif

            bool createdNew;
            using (Mutex mutex = new Mutex(true, MutexName, out createdNew))
            {
                if (!createdNew)
                {
                    MessageBox.Show(
                        "Quick IP Switcher 已经在运行。",
                        "Quick IP Switcher",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                bool startMinimized = false;
                for (int i = 0; i < args.Length; i++)
                {
                    if (string.Equals(args[i], "--startup", StringComparison.OrdinalIgnoreCase))
                    {
                        startMinimized = true;
                        break;
                    }
                }

                try
                {
                    Application.Run(new MainForm(startMinimized));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "程序发生未处理的错误：\r\n\r\n" + ex.Message,
                        "Quick IP Switcher",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private static bool IsElevated()
        {
            try
            {
                WindowsIdentity identity = WindowsIdentity.GetCurrent();
                WindowsPrincipal principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch
            {
                return false;
            }
        }
    }
}
