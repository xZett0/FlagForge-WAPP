using System;
using System.Web.UI;
using FlagForge.DAL;
using FlagForge.Helpers;

namespace FlagForge.Dashboard
{
    public partial class Dashboard : Page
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
    }
}
