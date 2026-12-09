// CertBlocker - утилита блокировки (недоверия) сертификатов в Windows.
// Версия без оформления: стандартный интерфейс WinForms.
// Интерфейс на двух языках (русский / английский), переключается на лету.
//
// Блокировка = добавление сертификата в хранилище недоверенных
// "Untrusted Certificates" (StoreName.Disallowed, StoreLocation.CurrentUser).
// Работает БЕЗ прав администратора, для текущего пользователя. После этого
// Windows и программы (Edge, Chrome, IE, .NET) перестают доверять сертификату.
//
// Все действия выполняются ТОЛЬКО по команде пользователя.
//
// Меры безопасности:
//   * защита от подмены DLL (DLL hijacking / binary planting);
//   * при загрузке файла берётся только публичная часть сертификата
//     (приватный ключ из .pfx не сохраняется на диск);
//   * освобождение объектов сертификатов (без утечки дескрипторов).
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Windows.Forms;

namespace CertBlocker
{
    internal static class Program
    {
        // --- Защита от подмены DLL (binary planting / DLL hijacking) ---
        // Критично для приложения с правами администратора, запускаемого из
        // каталога вроде Downloads: без этого Windows может подгрузить чужую
        // библиотеку из папки запуска. Ограничиваем поиск DLL только System32.
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool SetDefaultDllDirectories(uint DirectoryFlags);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool SetDllDirectory(string lpPathName);

        const uint LOAD_LIBRARY_SEARCH_SYSTEM32 = 0x00000800;

        [STAThread]
        static void Main(string[] args)
        {
            // Выполняем в самом начале, до загрузки прочих библиотек.
            try { SetDefaultDllDirectories(LOAD_LIBRARY_SEARCH_SYSTEM32); } catch { }
            try { SetDllDirectory(string.Empty); } catch { }

            I18n.Set(I18n.Detect(args));

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    internal enum Lang { Ru, En }

    internal static class I18n
    {
        public static Lang Current = Lang.Ru;

        // Язык при запуске: параметр --lang=ru|en (или /lang:en), иначе язык
        // интерфейса Windows. Выбор намеренно нигде не сохраняется: программа
        // не пишет в систему ничего, кроме хранилища Disallowed.
        public static Lang Detect(string[] args)
        {
            foreach (var a in args)
            {
                var s = a.TrimStart('-', '/').ToLowerInvariant();
                if (s == "lang=ru" || s == "lang:ru") return Lang.Ru;
                if (s == "lang=en" || s == "lang:en") return Lang.En;
            }
            return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ru" ? Lang.Ru : Lang.En;
        }

        public static void Set(Lang lang)
        {
            Current = lang;
            // Тексты исключений .NET попадают в строку состояния; так они
            // будут на выбранном языке, если он установлен в системе.
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(lang == Lang.Ru ? "ru-RU" : "en-US");
        }
    }

    // Строка интерфейса сразу на обоих языках: пропустить перевод нельзя —
    // конструктор требует оба варианта.
    internal sealed class Str
    {
        private readonly string ru, en;

        public Str(string ru, string en) { this.ru = ru; this.en = en; }

        public override string ToString() { return I18n.Current == Lang.Ru ? ru : en; }

        public string Format(params object[] args) { return string.Format(ToString(), args); }

        public static implicit operator string(Str s) { return s.ToString(); }
    }

    internal static class T
    {
        public static readonly Str Title = new Str(
            "CertBlocker — блокировка сертификатов Windows",
            "CertBlocker — Windows certificate blocker");
        public static readonly Str Header = new Str(
            "Добавьте сертификат в список НЕДОВЕРЕННЫХ (для текущего пользователя). После этого Windows и браузеры перестанут ему доверять. Права администратора не требуются. Действие — только по вашей команде.",
            "Add a certificate to the UNTRUSTED list (for the current user). Windows and browsers will then stop trusting it. Administrator rights are not required. Nothing is done without your command.");
        public static readonly Str LangName = new Str("Язык интерфейса", "Interface language");

        public static readonly Str BtnFromFile = new Str("Заблокировать из файла (.cer/.crt/.pem)…", "Block from file (.cer/.crt/.pem)…");
        public static readonly Str BtnRefresh = new Str("Обновить список", "Refresh list");
        public static readonly Str BtnExport = new Str("Экспорт выбранного (.cer)", "Export selected (.cer)");
        public static readonly Str LblSearch = new Str("Поиск установленных:", "Search installed:");
        public static readonly Str BtnSearch = new Str("Искать", "Search");
        public static readonly Str BtnBlockSel = new Str("Заблокировать выбранный", "Block selected");
        public static readonly Str LblBlocked = new Str(
            "Заблокированные сертификаты (Untrusted / Disallowed):",
            "Blocked certificates (Untrusted / Disallowed):");
        public static readonly Str BtnUnblock = new Str(
            "Разблокировать выбранный (вернуть доверие)",
            "Unblock selected (restore trust)");

        public static readonly Str ColName = new Str("Имя", "Name");
        public static readonly Str ColIssuerStore = new Str("Издатель / Хранилище", "Issuer / Store");
        public static readonly Str ColValidUntil = new Str("Действует до", "Valid until");
        public static readonly Str ColThumbprint = new Str("Отпечаток", "Thumbprint");

        public static readonly Str StReady = new Str("Готово. Выберите действие.", "Ready. Choose an action.");
        public static readonly Str StRefreshed = new Str("Список обновлён.", "List refreshed.");
        public static readonly Str StEnterQuery = new Str("Введите текст для поиска.", "Enter text to search for.");
        public static readonly Str StSearching = new Str("Поиск: {0} …", "Searching: {0} …");
        public static readonly Str StNothingFound = new Str("Ничего не найдено.", "Nothing found.");
        public static readonly Str StFound = new Str(
            "Найдено: {0}. Выберите и нажмите «Заблокировать выбранный».",
            "Found: {0}. Select one and click \"Block selected\".");
        public static readonly Str StBlocked = new Str("Заблокировано: {0}", "Blocked: {0}");
        public static readonly Str StAlreadyBlocked = new Str("Уже заблокирован: {0}", "Already blocked: {0}");
        public static readonly Str StError = new Str("Ошибка: {0}", "Error: {0}");
        public static readonly Str StReadError = new Str("Ошибка чтения файла: {0}", "Failed to read the file: {0}");
        public static readonly Str StSelectFoundFirst = new Str(
            "Сначала выберите сертификат в верхнем списке.",
            "Select a certificate in the upper list first.");
        public static readonly Str StSaved = new Str("Сохранено: {0}", "Saved: {0}");
        public static readonly Str StExportError = new Str("Ошибка экспорта: {0}", "Export failed: {0}");
        public static readonly Str StSelectBlocked = new Str(
            "Выберите сертификат в списке заблокированных.",
            "Select a certificate in the blocked list.");
        public static readonly Str StUnblocked = new Str("Разблокировано: {0}", "Unblocked: {0}");
        public static readonly Str StUnblockFailed = new Str("Не удалось разблокировать: {0}", "Failed to unblock: {0}");

        public static readonly Str OpenFilter = new Str(
            "Сертификаты (*.cer;*.crt;*.der;*.pem)|*.cer;*.crt;*.der;*.pem|Все файлы (*.*)|*.*",
            "Certificates (*.cer;*.crt;*.der;*.pem)|*.cer;*.crt;*.der;*.pem|All files (*.*)|*.*");
        public static readonly Str OpenTitle = new Str(
            "Выберите файл сертификата для блокировки",
            "Select a certificate file to block");
        public static readonly Str SaveFilter = new Str("Сертификат (*.cer)|*.cer", "Certificate (*.cer)|*.cer");
        public static readonly Str ConfirmUnblock = new Str(
            "Вернуть доверие сертификату:\n{0}\n\nОн будет удалён из списка недоверенных.",
            "Restore trust in the certificate:\n{0}\n\nIt will be removed from the untrusted list.");
        public static readonly Str ConfirmTitle = new Str("Подтверждение", "Confirmation");
    }

    internal class FoundCert
    {
        public X509Certificate2 Cert;
        public string Location;
        public string Store;
    }

    internal static class CertOps
    {
        public static string DisplayName(X509Certificate2 c)
        {
            if (!string.IsNullOrEmpty(c.FriendlyName)) return c.FriendlyName;
            var cn = c.GetNameInfo(X509NameType.SimpleName, false);
            if (!string.IsNullOrEmpty(cn)) return cn;
            return c.Subject;
        }

        public static string IssuerShort(X509Certificate2 c)
        {
            var s = c.GetNameInfo(X509NameType.SimpleName, true);
            return string.IsNullOrEmpty(s) ? c.Issuer : s;
        }

        // Заблокировать: добавить в CurrentUser\Disallowed (без прав администратора).
        // "ok" | "already" | "error:<msg>"
        public static string Block(X509Certificate2 cert)
        {
            var store = new X509Store(StoreName.Disallowed, StoreLocation.CurrentUser);
            try
            {
                store.Open(OpenFlags.ReadWrite);
                bool exists = false;
                foreach (var c in store.Certificates)
                {
                    if (c.Thumbprint == cert.Thumbprint) exists = true;
                    c.Dispose();
                }
                if (exists) return "already";
                store.Add(cert);
                return "ok";
            }
            catch (Exception ex) { return "error:" + ex.Message; }
            finally { store.Close(); }
        }

        public static bool Unblock(string thumbprint)
        {
            var store = new X509Store(StoreName.Disallowed, StoreLocation.CurrentUser);
            try
            {
                store.Open(OpenFlags.ReadWrite);
                var toRemove = store.Certificates.Cast<X509Certificate2>()
                    .Where(c => c.Thumbprint == thumbprint).ToList();
                if (toRemove.Count == 0) return false;
                foreach (var c in toRemove) store.Remove(c);
                return true;
            }
            catch { return false; }
            finally { store.Close(); }
        }

        public static List<X509Certificate2> GetBlocked()
        {
            var store = new X509Store(StoreName.Disallowed, StoreLocation.CurrentUser);
            var result = new List<X509Certificate2>();
            try
            {
                store.Open(OpenFlags.ReadOnly);
                foreach (var c in store.Certificates) result.Add(c);
            }
            catch { }
            finally { store.Close(); }
            return result;
        }

        public static List<FoundCert> FindInstalled(string query)
        {
            var locations = new[] { StoreLocation.LocalMachine, StoreLocation.CurrentUser };
            var names = new[] { StoreName.Root, StoreName.CertificateAuthority, StoreName.AuthRoot, StoreName.My };
            var found = new List<FoundCert>();
            foreach (var loc in locations)
            {
                foreach (var sn in names)
                {
                    var store = new X509Store(sn, loc);
                    try
                    {
                        store.Open(OpenFlags.ReadOnly);
                        foreach (var c in store.Certificates)
                        {
                            bool match = string.IsNullOrEmpty(query)
                                || (c.Subject != null && c.Subject.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                                || (!string.IsNullOrEmpty(c.FriendlyName) && c.FriendlyName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);
                            if (match)
                                found.Add(new FoundCert { Cert = c, Location = loc.ToString(), Store = sn.ToString() });
                            else
                                c.Dispose(); // не подошёл — освобождаем сразу
                        }
                    }
                    catch { }
                    finally { store.Close(); }
                }
            }
            // уникализация по отпечатку с освобождением дубликатов
            var byThumb = new Dictionary<string, FoundCert>();
            foreach (var f in found)
            {
                if (byThumb.ContainsKey(f.Cert.Thumbprint)) f.Cert.Dispose();
                else byThumb[f.Cert.Thumbprint] = f;
            }
            return new List<FoundCert>(byThumb.Values);
        }
    }

    internal class MainForm : Form
    {
        private ListView lstFound;
        private ListView lstBlocked;
        private TextBox txtSearch;
        private Label lblStatus;

        private Label lblHeader;
        private Label lblSearch;
        private Label lblBlocked;
        private Button btnFromFile;
        private Button btnRefresh;
        private Button btnExport;
        private Button btnSearch;
        private Button btnBlockSel;
        private Button btnUnblock;
        private ComboBox cmbLang;

        // Последнее сообщение хранится как шаблон + аргументы, чтобы при
        // смене языка строка состояния перевелась вместе с остальным окном.
        private Str statusMsg = T.StReady;
        private object[] statusArgs = new object[0];
        private bool statusError;

        public MainForm()
        {
            Size = new Size(820, 600);
            // Шире оригинальных 700: при меньшей ширине список языка,
            // прижатый к правому краю, наезжал бы на кнопку экспорта.
            MinimumSize = new Size(780, 500);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9F);

            lblHeader = new Label
            {
                Location = new Point(12, 10),
                Size = new Size(786, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            Controls.Add(lblHeader);

            btnFromFile = new Button { Location = new Point(12, 50), Size = new Size(260, 30) };
            btnFromFile.Click += BtnFromFile_Click;
            Controls.Add(btnFromFile);

            btnRefresh = new Button { Location = new Point(282, 50), Size = new Size(150, 30) };
            btnRefresh.Click += (s, e) => { UpdateBlocked(); SetStatus(false, T.StRefreshed); };
            Controls.Add(btnRefresh);

            btnExport = new Button { Location = new Point(442, 50), Size = new Size(200, 30) };
            btnExport.Click += (s, e) => ExportSelectedFound();
            Controls.Add(btnExport);

            lblSearch = new Label { Location = new Point(12, 92), Size = new Size(150, 20) };
            Controls.Add(lblSearch);

            txtSearch = new TextBox { Location = new Point(166, 90), Size = new Size(190, 24) };
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { DoSearch(txtSearch.Text.Trim()); e.SuppressKeyPress = true; } };
            Controls.Add(txtSearch);

            btnSearch = new Button { Location = new Point(362, 89), Size = new Size(80, 26) };
            btnSearch.Click += (s, e) => DoSearch(txtSearch.Text.Trim());
            Controls.Add(btnSearch);

            btnBlockSel = new Button { Location = new Point(448, 89), Size = new Size(200, 26) };
            btnBlockSel.Click += (s, e) => BlockSelectedFound();
            Controls.Add(btnBlockSel);

            lstFound = new ListView
            {
                Location = new Point(12, 122),
                Size = new Size(786, 170),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                MultiSelect = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            lstFound.Columns.Add("", 300);
            lstFound.Columns.Add("", 250);
            lstFound.Columns.Add("", 110);
            lstFound.Columns.Add("", 300);
            lstFound.DoubleClick += (s, e) => BlockSelectedFound();
            Controls.Add(lstFound);

            lblBlocked = new Label
            {
                Location = new Point(12, 302),
                Size = new Size(500, 20),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            Controls.Add(lblBlocked);

            lstBlocked = new ListView
            {
                Location = new Point(12, 326),
                Size = new Size(786, 170),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                MultiSelect = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            lstBlocked.Columns.Add("", 320);
            lstBlocked.Columns.Add("", 120);
            lstBlocked.Columns.Add("", 320);
            Controls.Add(lstBlocked);

            btnUnblock = new Button
            {
                Location = new Point(12, 506),
                Size = new Size(300, 32),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnUnblock.Click += (s, e) => UnblockSelected();
            Controls.Add(btnUnblock);

            lblStatus = new Label
            {
                Location = new Point(325, 512),
                Size = new Size(473, 24),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            Controls.Add(lblStatus);

            cmbLang = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(698, 54),
                Size = new Size(100, 23),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            cmbLang.Items.Add("Русский");
            cmbLang.Items.Add("English");
            cmbLang.SelectedIndex = I18n.Current == Lang.Ru ? 0 : 1;
            cmbLang.SelectedIndexChanged += (s, e) =>
            {
                I18n.Set(cmbLang.SelectedIndex == 0 ? Lang.Ru : Lang.En);
                ApplyLanguage();
            };
            Controls.Add(cmbLang);

            ApplyLanguage();
            UpdateBlocked();
        }

        private void ApplyLanguage()
        {
            Text = T.Title;
            lblHeader.Text = T.Header;
            cmbLang.AccessibleName = T.LangName;
            btnFromFile.Text = T.BtnFromFile;
            btnRefresh.Text = T.BtnRefresh;
            btnExport.Text = T.BtnExport;
            lblSearch.Text = T.LblSearch;
            btnSearch.Text = T.BtnSearch;
            btnBlockSel.Text = T.BtnBlockSel;
            lstFound.Columns[0].Text = T.ColName;
            lstFound.Columns[1].Text = T.ColIssuerStore;
            lstFound.Columns[2].Text = T.ColValidUntil;
            lstFound.Columns[3].Text = T.ColThumbprint;
            lblBlocked.Text = T.LblBlocked;
            lstBlocked.Columns[0].Text = T.ColName;
            lstBlocked.Columns[1].Text = T.ColValidUntil;
            lstBlocked.Columns[2].Text = T.ColThumbprint;
            btnUnblock.Text = T.BtnUnblock;
            RenderStatus();
        }

        private void SetStatus(bool error, Str msg, params object[] args)
        {
            statusMsg = msg;
            statusArgs = args;
            statusError = error;
            RenderStatus();
        }

        private void RenderStatus()
        {
            lblStatus.Text = statusMsg.Format(statusArgs);
            lblStatus.ForeColor = statusError ? Color.FromArgb(160, 0, 0) : Color.FromArgb(0, 100, 0);
        }

        private void UpdateBlocked()
        {
            lstBlocked.BeginUpdate();
            lstBlocked.Items.Clear();
            foreach (var c in CertOps.GetBlocked())
            {
                var item = new ListViewItem(CertOps.DisplayName(c));
                item.SubItems.Add(c.NotAfter.ToString("yyyy-MM-dd"));
                item.SubItems.Add(c.Thumbprint);
                item.Tag = c.Thumbprint;   // храним только отпечаток, не сам объект
                lstBlocked.Items.Add(item);
                c.Dispose();               // объект сертификата больше не нужен
            }
            lstBlocked.EndUpdate();
        }

        private void FillFound(List<FoundCert> results)
        {
            // Освобождаем сертификаты предыдущего поиска, чтобы не копить дескрипторы.
            foreach (ListViewItem it in lstFound.Items)
            {
                var old = it.Tag as X509Certificate2;
                if (old != null) old.Dispose();
            }
            lstFound.BeginUpdate();
            lstFound.Items.Clear();
            foreach (var r in results)
            {
                var item = new ListViewItem(CertOps.DisplayName(r.Cert));
                item.SubItems.Add(CertOps.IssuerShort(r.Cert) + "  [" + r.Location + "\\" + r.Store + "]");
                item.SubItems.Add(r.Cert.NotAfter.ToString("yyyy-MM-dd"));
                item.SubItems.Add(r.Cert.Thumbprint);
                item.Tag = r.Cert;
                lstFound.Items.Add(item);
            }
            lstFound.EndUpdate();
            if (lstFound.Items.Count > 0) lstFound.Items[0].Selected = true;
        }

        private void DoSearch(string query)
        {
            if (string.IsNullOrEmpty(query)) { SetStatus(true, T.StEnterQuery); return; }
            SetStatus(false, T.StSearching, query);
            var found = CertOps.FindInstalled(query);
            FillFound(found);
            if (found.Count == 0)
                SetStatus(true, T.StNothingFound);
            else
                SetStatus(false, T.StFound, found.Count);
        }

        private void DoBlock(X509Certificate2 cert)
        {
            var name = CertOps.DisplayName(cert);
            var res = CertOps.Block(cert);
            if (res == "ok") { SetStatus(false, T.StBlocked, name); UpdateBlocked(); }
            else if (res == "already") SetStatus(false, T.StAlreadyBlocked, name);
            else SetStatus(true, T.StError, res.Substring(6));
        }

        private void BtnFromFile_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = T.OpenFilter;
                dlg.Title = T.OpenTitle;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    X509Certificate2 pub = null;
                    try
                    {
                        // Берём ТОЛЬКО публичную часть (RawData), чтобы не сохранять
                        // на диск приватный ключ из возможного .pfx.
                        using (var loaded = new X509Certificate2(dlg.FileName))
                            pub = new X509Certificate2(loaded.RawData);
                        DoBlock(pub);
                    }
                    catch (Exception ex) { SetStatus(true, T.StReadError, ex.Message); }
                    finally { if (pub != null) pub.Dispose(); }
                }
            }
        }

        private void ExportSelectedFound()
        {
            if (lstFound.SelectedItems.Count == 0) { SetStatus(true, T.StSelectFoundFirst); return; }
            var cert = (X509Certificate2)lstFound.SelectedItems[0].Tag;
            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = T.SaveFilter;
                var nm = CertOps.DisplayName(cert);
                foreach (var ch in System.IO.Path.GetInvalidFileNameChars()) nm = nm.Replace(ch, '_');
                dlg.FileName = (nm.Length > 60 ? nm.Substring(0, 60) : nm) + ".cer";
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try
                {
                    System.IO.File.WriteAllBytes(dlg.FileName, cert.Export(X509ContentType.Cert));
                    SetStatus(false, T.StSaved, dlg.FileName);
                }
                catch (Exception ex) { SetStatus(true, T.StExportError, ex.Message); }
            }
        }

        private void BlockSelectedFound()
        {
            if (lstFound.SelectedItems.Count == 0) { SetStatus(true, T.StSelectFoundFirst); return; }
            DoBlock((X509Certificate2)lstFound.SelectedItems[0].Tag);
        }

        private void UnblockSelected()
        {
            if (lstBlocked.SelectedItems.Count == 0) { SetStatus(true, T.StSelectBlocked); return; }
            var thumb = (string)lstBlocked.SelectedItems[0].Tag;
            var name = lstBlocked.SelectedItems[0].Text;
            var r = MessageBox.Show(T.ConfirmUnblock.Format(name),
                T.ConfirmTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                if (CertOps.Unblock(thumb)) { SetStatus(false, T.StUnblocked, name); UpdateBlocked(); }
                else SetStatus(true, T.StUnblockFailed, name);
            }
        }
    }
}
