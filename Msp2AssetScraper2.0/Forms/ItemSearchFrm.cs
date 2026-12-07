using Msp2AssetScraper2._0.MSP2;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Msp2AssetScraper2._0.Forms
{
    public partial class ItemSearchFrm : Form
    {
        public JArray SrchResults { get; private set; }

        private const int MaxAssets = 500;
        private const int MaxFromTo = 1000;

        public ItemSearchFrm()
        {
            CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();
        }

        private void closeBtn_Click(object sender, EventArgs e)
            => Close();

        private void fromId_ValueChanged(object sender, EventArgs e)
        {
            if(fromId.Value == 0)
            {
                toId.Value = 0;
                return;
            }

            if(toId.Value < fromId.Value)
            {
                toId.Value = fromId.Value;
                return;
            }

            if(fromId.Value > fromId.Maximum)
            {
                fromId.Value = fromId.Maximum;
                return;
            }

            if(fromId.Value < fromId.Minimum)
            {
                fromId.Value = fromId.Minimum;
                return;
            }
        }
        private void toId_ValueChanged(object sender, EventArgs e)
        {
            if(toId.Value < fromId.Value)
            {
                toId.Value = fromId.Value;
                return;
            }

            if(toId.Value > toId.Maximum)
            {
                toId.Value = toId.Maximum;
                return;
            }

            if(toId.Value < toId.Minimum)
            {
                toId.Value = toId.Minimum;
                return;
            }
        }

        private async void execBtn_Click(object sender, EventArgs e)
        {
            var prevName = execBtn.Text;

            if(assetsTxt.Text != string.Empty)
            {
                // Start a search for item data using asset names. (Split by comma)
                var assetsSplit = assetsTxt.Text.Split(',');

                // Limit to 500 items to search at once.
                if(assetsSplit.Length > MaxAssets)
                {
                    MessageBox.Show($"You can only search up to {MaxAssets} items using asset names at once.\n\nAmount Entered => {assetsSplit.Length}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                execBtn.Text = "Searching ...";
                await Task.Delay(1000);
                SrchResults = new JArray((await Server.GetCuratedItemsDataLookupAsync(assetsSplit))?.Cast<JObject>()?.Where(item => item.ContainsKey("additionalData")));

                if(SrchResults is null || SrchResults?.Count == 0 || SrchResults?[0]?.Type == JTokenType.Null)
                {
                    execBtn.Text = prevName;
                    MessageBox.Show("There was a problem with searching for your items, please try again ...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Close();
                return;
            }

            if(fromId.Value > 0 && toId.Value > 0 && toId.Value > fromId.Value)
            {
                // Limit to 1000 ids that can be searched at once.
                if(toId.Value - fromId.Value > MaxFromTo)
                {
                    MessageBox.Show($"You can only search up to {MaxFromTo} itemIDs at once.\n\nAmount Entered => {toId.Value - fromId.Value}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var idList = new List<int>();

                for(var i = Convert.ToInt32(fromId.Value); i <= Convert.ToInt32(toId.Value); i++)
                    if(!idList.Contains(i))
                        idList.Add(i);

                execBtn.Text = "Searching ...";
                await Task.Delay(1000);
                SrchResults = new JArray((await Server.GetCuratedItemsDataAsync(idList.ToArray()))?.Cast<JObject>()?.Where(item => item.ContainsKey("additionalData")));

                if(SrchResults is null || SrchResults?.Count == 0 || SrchResults?[0]?.Type == JTokenType.Null)
                {
                    execBtn.Text = prevName;
                    MessageBox.Show("There was a problem with searching for your items, please try again ...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Close();
                return;
            }

            if(actorInvenTxt.Text != string.Empty)
            {
                execBtn.Text = "Checking Actor ...";
                await Task.Delay(500);
                var srchRes = await Server.GetProfileIdByUserAsync(actorInvenTxt.Text);

                if(srchRes is null)
                {
                    execBtn.Text = prevName;
                    MessageBox.Show("There was a problem finding the actor's profileId, please make sure the username is entered correctly and try again!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if(srchRes == "N/A")
                {
                    execBtn.Text = prevName;
                    MessageBox.Show("There was a problem finding the actor's profileId, please make sure the username is entered correctly and try again!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                execBtn.Text = "Grabbing Inventory ...";
                await Task.Delay(1000);
                var itemRes = await Server.GetPlayerItemsAsync(srchRes);

                if(itemRes is null || itemRes?.Count == 0)
                {
                    execBtn.Text = prevName;
                    MessageBox.Show($"There was a problem with searching for actor '{srchRes}' items or they have no items, please try again ...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var idList = new List<string>();

                foreach(var item in itemRes)
                    if(!idList.Contains(item["itemId"].Value<string>()))
                        idList.Add(item["itemId"].Value<string>());

                if(idList.Count > MaxFromTo)
                {
                    File.WriteAllText($"{srchRes}.json", new JArray(idList.Select(x => Convert.ToInt32(x))).ToString());
                    MessageBox.Show($"There were too many items to be searched at once ({idList.Count} > {MaxFromTo}), so all of the actor's itemIds have been placed in '{srchRes}.json' to use for anything else.", "Uh Oh!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                execBtn.Text = "Searching ...";
                await Task.Delay(1000);
                SrchResults = new JArray((await Server.GetCuratedItemsDataAsync(idList.ToArray()))?.Cast<JObject>()?.Where(item => item.ContainsKey("additionalData")));

                if(SrchResults is null || SrchResults?.Count == 0 || SrchResults?[0]?.Type == JTokenType.Null)
                {
                    execBtn.Text = prevName;
                    MessageBox.Show("There was a problem with searching for your items, please try again ...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Close();
                return;
            }

            MessageBox.Show("Please choose an option to fill out in order to continue!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        
    }
}
