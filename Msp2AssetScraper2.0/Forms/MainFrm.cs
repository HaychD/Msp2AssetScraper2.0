using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using Msp2AssetScraper2._0.MSP2;
using System.Linq;
using System.Collections.Generic;
using System.Net;
using Guna.UI2.WinForms;
using Msp2AssetScraper2._0.Extensions;
using Msp2AssetScraper2._0.Forms.Controls;

namespace Msp2AssetScraper2._0.Forms
{
    public partial class MainFrm : Form
    {
        private bool processing = false;

        public MainFrm()
        {
            HttpWebRequest.DefaultWebProxy = new WebProxy();
            CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();
        }

        #region AssetFunctions
        private async Task DownloadFileAsync(string assetName, string outPath)
            => await Task.Run(async () =>
            {
                try
                {
                    if(assetName.EndsWith(".png"))
                        assetName = assetName.Replace(".png", "_preview");

                    byte[] fileData = await Server.GetAssetPreviewBytesAsync(assetName);

                    if(!(fileData is null))
                        File.WriteAllBytes($@"{outPath}\{assetName}.bundle", fileData);
                }
                catch(Exception)
                {
                }
            });

        private async Task<IEnumerable<JObject>> RunExtractorScript(string inDirectory)
            => await Task.Run(() =>
            {
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "BundleHelper.exe",
                    Arguments = $"-o \"json\" \"{inDirectory}\"",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                StringBuilder output = new StringBuilder();
                StringBuilder error = new StringBuilder();

                using(Process process = Process.Start(startInfo))
                {
                    process.OutputDataReceived += (sender, e) =>
                    {
                        if(!(e.Data is null))
                            output.AppendLine(e.Data);
                    };

                    process.ErrorDataReceived += (sender, e) =>
                    {
                        if(!(e.Data is null))
                            error.AppendLine(e.Data);
                    };

                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();

                    process.WaitForExit();
                }

                if(error.Length > 0)
                {
                    if(Visible)
                        new Guna2MessageDialog()
                        {
                            Parent = this,
                            Style = MessageDialogStyle.Dark,
                            Icon = MessageDialogIcon.Error
                        }.Show(error.ToString(), "Uh Oh!");
                    else
                        MessageBox.Show(error.ToString(), "Uh Oh!", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    error.Clear();
                    return Enumerable.Empty<JObject>();
                }

                if(output.Length > 0)
                {
                    var outRes = JArray.Parse(output.ToString()).Cast<JObject>();
                    output.Clear();
                    return outRes;
                }

                return Enumerable.Empty<JObject>();
            });
        #endregion

        #region FormFunctions
        private void EndProcess()
            => Process.GetCurrentProcess().Kill();

        private int MemClear(Type controlType)
        {
            try
            {
                if(controlType == typeof(ItemControl))
                {
                    var controls = invenPanel.Controls.OfType<ItemControl>().ToList();

                    foreach(var control in controls)
                    {
                        Application.DoEvents();

                        if(invenPanel.Controls.Count == 0)
                            break;

                        control.ItemSprite.Dispose();
                        control.ItemSprite = null;
                        control.BaseForm = null;
                        control.Dispose();
                    }

                    return 0;
                }

                // Somehow couldn't detect anything, just clear.
                invenPanel.Controls.Clear();
                return 1;
            }
            catch (Exception x) { MessageBox.Show(x.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return -1; }
        }

        private async void MainFrm_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.Control && e.KeyCode == Keys.H)
            {
                new Guna2MessageDialog()
                {
                    Parent = this,
                    Style = MessageDialogStyle.Dark,
                    Icon = MessageDialogIcon.Information
                }.Show("CTRL + H => Show list of cmds.\nCTRL + N => Start a new item search either by asset name(s), range of itemIDs, or a players inventory.\nCTRL + S => Begin the saving process for the image previews of the selected items if there are any." +
                "\nCTRL + A => Selects all of tne unselected items (who would've guessed).\nCTRL + U => Unselects all of the selected items.\nCTRL + C => Clears all items from the application including any leftover memory. Note that this happens Synchronously, so please don't touch the program as it's clearing as it could freeze.\n\nOptionally, you can drag a folder containing asset bundles into the tool to extract those. NOTE that this will delete your folder of bundle files afterwards! So be sure to save a copy if needed.", "Command List");
                return;
            }

            if(processing)
            {
                new Guna2MessageDialog()
                {
                    Parent = this,
                    Style = MessageDialogStyle.Dark,
                    Icon = MessageDialogIcon.Error
                }.Show("Looks like you're still processing some stuff in the background... Please wait for everything to complete in order to continue with a new task!", "Hold It!");
                return;
            }

            // Clearing ItemControl memory after processing
            if(e.Control && e.KeyCode == Keys.C && invenPanel.Controls.Count > 0)
            {
                processing = true;

                if(MemClear(typeof(ItemControl)) == -1)
                {
                    new Guna2MessageDialog()
                    {
                        Parent = this,
                        Style = MessageDialogStyle.Dark,
                        Icon = MessageDialogIcon.Error
                    }.Show("There was some problem with clearing memory...\nResult => -1", "Uh Oh!");
                    return;
                }

                processing = false;
            }

            if(e.Control && e.KeyCode == Keys.N)
            {
                processing = true;
                var itemSrch = new ItemSearchFrm();
                _ = new BlurFrm(this, itemSrch);

                if(itemSrch.SrchResults?.Count > 0)
                {
                    var nowStr = $@"C:\Users\{Environment.UserName}\AppData\Local\Temp\{DateTime.UtcNow:MMddyyyy-HH-mm-ss}_bundles";
                    Directory.CreateDirectory(nowStr);

                    var taskList = new List<Task>();
                    procLbl.Text = $"Attempting To Process {itemSrch.SrchResults.Count}\nBundles, Please Wait ...";
                    procLbl.Left = (waitPanel.ClientSize.Width - procLbl.ClientSize.Width) / 2;
                    waitPanel.Show();

                    foreach(var item in itemSrch.SrchResults)
                        if(item["additionalData"]["NebulaData"].Value<JObject>().ContainsKey("Snapshot"))
                            taskList.Add(DownloadFileAsync(item["additionalData"]["NebulaData"]["Snapshot"].Value<string>(), nowStr));

                    await Task.WhenAll(taskList);
                    IEnumerable<string> filesBak;

                    if(!(filesBak = Directory.GetFiles(nowStr).Where(file => Path.GetExtension(file).ToLower() == ".bundle")).Any())
                    {
                        new Guna2MessageDialog()
                        {
                            Parent = this,
                            Style = MessageDialogStyle.Dark,
                            Icon = MessageDialogIcon.Error
                        }.Show($"Unable to detect any bundle files within the temporarily created folder.\n\nPATH => {nowStr}", "Uh Oh!");
                        Directory.Delete(nowStr); // Assuming there are 0 files in the folder if no bundle files were downloaded.
                        waitPanel.Hide();
                        processing = false;
                        return;
                    }

                    procLbl.Text = $"Processing {filesBak.Count()} Images\nPlease Wait ...";
                    procLbl.Left = (waitPanel.ClientSize.Width - procLbl.ClientSize.Width) / 2;
                    var fileDataRes = await RunExtractorScript(nowStr);

                    if(!fileDataRes.Any())
                    {
                        Clipboard.SetText(nowStr);
                        new Guna2MessageDialog()
                        {
                            Parent = this,
                            Style = MessageDialogStyle.Dark,
                            Icon = MessageDialogIcon.Error
                        }.Show($"Unable to process the images for some reason... The temp PATH has been copied to your clipboard so you can access the bundle files to use later.\n\nPATH => {nowStr}", "Uh Oh!");
                        waitPanel.Hide();
                        processing = false;
                        return;
                    }

                    procLbl.Text = "Applying Item Data\nPlease Wait ...";
                    procLbl.Left = (waitPanel.ClientSize.Width - procLbl.ClientSize.Width) / 2;

                    MemClear(invenPanel.Controls.Count > 0 ? typeof(ItemControl) : null);
                    await Task.Delay(500);

                    foreach(var item in fileDataRes)
                        foreach(var item2 in itemSrch.SrchResults.Where(itemData => itemData["additionalData"]["NebulaData"].Value<JObject>().ContainsKey("Snapshot")))
                            if(item2["additionalData"]["NebulaData"]["Snapshot"].Value<string>() == item["file_name"].Value<string>().Replace(".png", string.Empty))
                            {
                                using(var mstream = new MemoryStream(item["data"].Value<string>().Base64DecodeBytesEx()))
                                    invenPanel.Controls.Add(new ItemControl(this, item2["nameResourceIdentifier"].Value<string>(), item2["id"].Value<int>(), item2["additionalData"]["NebulaData"].Value<JObject>().ContainsKey("DefaultColors") ? item2["additionalData"]["NebulaData"]["DefaultColors"].Value<string>() : null, item["file_name"].Value<string>(), Image.FromStream(mstream))
                                    {
                                        AccessibleDescription = item2.ToString()
                                    });

                                break;
                            }
                }

                itemSrch.Dispose();
                waitPanel.Hide();
                processing = false;
                return;
            }

            if(e.Control && e.KeyCode == Keys.S && invenPanel.Controls.Count > 0)
            {
                processing = true;
                var assetsDataNeeded = new List<string>();
                var outFolder = $"{DateTime.UtcNow:MMddyyyy-HH-mm-ss}_extracted";

                procLbl.Text = "Initiating Saving Process\nPlease Wait ...";
                procLbl.Left = (waitPanel.ClientSize.Width - procLbl.ClientSize.Width) / 2;
                waitPanel.Show();
                await Task.Delay(1000);

                foreach(ItemControl item in invenPanel.Controls.Cast<ItemControl>().Where(item => item.Selected))
                {
                    if(!Directory.Exists(outFolder))
                        Directory.CreateDirectory(outFolder);

                    item.ItemSprite.Save($@"{outFolder}\{item.ItemAsset}", item.ItemSprite.RawFormat);

                    if(!string.IsNullOrEmpty(item.AccessibleDescription))
                        File.WriteAllText($@"{outFolder}\{item.ItemAsset.Replace("_preview.png", ".json")}", item.AccessibleDescription);

                    if(string.IsNullOrEmpty(item.AccessibleDescription) && !assetsDataNeeded.Contains(item.ItemAsset.Replace("_preview.png", string.Empty)))
                        assetsDataNeeded.Add(item.ItemAsset.Replace("_preview.png", string.Empty));
                }

                if(assetsDataNeeded.Count > 0)
                {
                    var lookupRes = (await Server.GetCuratedItemsDataLookupAsync(assetsDataNeeded.ToArray()))?.Cast<JObject>()?.Where(item => item.ContainsKey("additionalData"))?.ToList();

                    if(lookupRes?.Count > 0)
                        foreach(var item in lookupRes)
                            if(item["additionalData"]["NebulaData"].Value<JObject>().ContainsKey("Snapshot"))
                                File.WriteAllText($@"{outFolder}\{item["additionalData"]["NebulaData"]["Snapshot"].Value<string>().Replace("_preview", ".json")}", item.ToString());
                }

                if(Directory.Exists(outFolder))
                    new Guna2MessageDialog()
                    {
                        Parent = this,
                        Style = MessageDialogStyle.Dark,
                        Icon = MessageDialogIcon.Information
                    }.Show("Finished saving your preview files along with any item data in separate JSON files if available :D", "Done!");

                waitPanel.Hide();
                processing = false;
                return;
            }

            if(e.Control && e.KeyCode == Keys.A && invenPanel.Controls.Count > 0)
            {
                foreach(ItemControl item in invenPanel.Controls.Cast<ItemControl>().Where(item => !item.Selected))
                    item.Selected = true;

                return;
            }

            if(e.Control && e.KeyCode == Keys.U && invenPanel.Controls.Count > 0)
            {
                foreach(ItemControl item in invenPanel.Controls.Cast<ItemControl>().Where(item => item.Selected))
                    item.Selected = false;

                return;
            }
        }

        private void MainFrm_Load(object sender, EventArgs e)
        {
            /*var fingerPrintUUID = UUID.GenerateKey(Environment.OSVersion.ToString() + Environment.UserName + Environment.MachineName + "msp2assetscraper2.0");

            if (fingerPrintUUID is null)
                EndProcess();

            if (!File.Exists($"{fingerPrintUUID}.zen"))
            {
                Clipboard.SetText(fingerPrintUUID);
                MessageBox.Show($"Please paste keyCode to the developer for a keyFile in return to gain access (copied to clipboard):\n{fingerPrintUUID}", "Access Required!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                EndProcess();
            }
            else
            {
                var keyAuth = File.ReadAllText($"{fingerPrintUUID}.zen");

                if (keyAuth.Length < fingerPrintUUID.Length)
                    EndProcess();

                for (int i = 0; i < keyAuth.Length; i++)
                {
                    var isHex = (keyAuth[i] >= '0' && keyAuth[i] <= '9') ||
                     (keyAuth[i] >= 'a' && keyAuth[i] <= 'f') ||
                     (keyAuth[i] >= 'A' && keyAuth[i] <= 'F');

                    if (!isHex)
                        EndProcess();
                }
            }*/
        }

        private void MainFrm_Shown(object sender, EventArgs e)
        {
            var loginFrm = new LoginFrm();
            _ = new BlurFrm(this, loginFrm);
            loginFrm.Dispose();
        }

        private void invenPanel_DragEnter(object sender, DragEventArgs e)
        {
            if(!(e.Data is null))
                if(e.Data.GetDataPresent(DataFormats.FileDrop))
                    e.Effect = DragDropEffects.Copy;
                else
                    e.Effect = DragDropEffects.None;
        }

        private async void invenPanel_DragDrop(object sender, DragEventArgs e)
        {
            if(!(e.Data is null))
            {
                string[] bundleDir = (string[])e.Data.GetData(DataFormats.FileDrop);

                if(bundleDir.Length < 1 || bundleDir.Length > 1)
                {
                    new Guna2MessageDialog()
                    {
                        Parent = this,
                        Style = MessageDialogStyle.Dark,
                        Icon = MessageDialogIcon.Error
                    }.Show("Please only import 1 file (folder) containing bundle files.", "Uh Oh!");
                    return;
                }

                if(!Directory.Exists(bundleDir[0]))
                {
                    new Guna2MessageDialog()
                    {
                        Parent = this,
                        Style = MessageDialogStyle.Dark,
                        Icon = MessageDialogIcon.Error
                    }.Show("Please only import a folder (directory) containing bundle files.", "Uh Oh!");
                    return;
                }

                IEnumerable<string> filesBak;

                if(!(filesBak = Directory.GetFiles(bundleDir[0]).Where(file => Path.GetExtension(file).ToLower() == ".bundle")).Any())
                {
                    new Guna2MessageDialog()
                    {
                        Parent = this,
                        Style = MessageDialogStyle.Dark,
                        Icon = MessageDialogIcon.Error
                    }.Show("Unable to detect any bundle files within the folder you provided.", "Uh Oh!");
                    return;
                }

                if(new Guna2MessageDialog()
                {
                    Parent = this,
                    Style = MessageDialogStyle.Dark,
                    Icon = MessageDialogIcon.Warning,
                    Buttons = MessageDialogButtons.YesNo
                }.Show("NOTE that this will delete your folder of bundle files afterwards! (Save a copy if needed) Are you sure you'd like to continue?", "Confirmation") == DialogResult.Yes)
                {
                    processing = true;
                    procLbl.Text = $"Processing {filesBak.Count()} Images\nPlease Wait ...";
                    procLbl.Left = (waitPanel.ClientSize.Width - procLbl.ClientSize.Width) / 2;
                    waitPanel.Show();
                    var fileDataRes = await RunExtractorScript(bundleDir[0]);

                    if(!(fileDataRes is null))
                    {
                        invenPanel.Controls.Clear();

                        foreach(var item in fileDataRes)
                            invenPanel.Controls.Add(new ItemControl(this, itemAsset: item["file_name"].Value<string>(), itemSprite: Image.FromStream(new MemoryStream(item["data"].Value<string>().Base64DecodeBytesEx()))));
                    }

                    waitPanel.Hide();
                    processing = false;
                }
            }
        }
        #endregion
    }
}
