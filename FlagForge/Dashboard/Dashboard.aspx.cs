using System;
using System.Collections.Generic;
using System.Text;
using FlagForge.DAL;
using FlagForge.Helpers;

namespace FlagForge.Dashboard
{
    public partial class Dashboard : BasePage
    {
        private readonly StatsRepository _stats = new StatsRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireLogin();   // guests get bounced to Login

            if (!IsPostBack)
                LoadStats();
        }

        private void LoadStats()
        {
            int uid = AuthHelper.CurrentUserId;

            var s = _stats.GetUserStats(uid);
            litPoints.Text = s.TotalPoints.ToString("N0");
            litRank.Text = s.Rank.ToString();
            litPlayers.Text = s.TotalPlayers > 0 ? " of " + s.TotalPlayers : "";
            litSolves.Text = s.SolveCount.ToString();

            if (s.SolveCount > 0)
                BuildBreakdown(uid);

            var recent = _stats.GetRecentSolves(uid, 8);
            if (recent.Count == 0)
            {
                pnlEmpty.Visible = true;
            }
            else
            {
                rptRecent.DataSource = recent;
                rptRecent.DataBind();
            }
        }

        private void BuildBreakdown(int uid)
        {
            Dictionary<string, int> byDiff = _stats.GetSolvesByDifficulty(uid);

            var sb = new StringBuilder();
            foreach (string diff in new[] { "Easy", "Medium", "Hard", "Insane" })
            {
                int n;
                byDiff.TryGetValue(diff, out n);
                sb.Append("<div><span class='badge badge-" + diff.ToLower() + "'>" + diff
                          + "</span> <b style='margin-left:6px;'>" + n + "</b></div>");
            }
            litBreakdown.Text = sb.ToString();
            pnlBreakdown.Visible = true;
        }
    }
}
