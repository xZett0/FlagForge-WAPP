using System;
using FlagForge.DAL;
using FlagForge.Helpers;

namespace FlagForge.Leaderboard
{
    // Public global ranking with an all-time / this-month toggle.
    public partial class Global : BasePage
    {
        private readonly LeaderboardRepository _board = new LeaderboardRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Bind();
        }

        private void Bind()
        {
            DateTime? since = null;
            if (ddlRange.SelectedValue == "month")
            {
                var now = DateTime.Now;
                since = new DateTime(now.Year, now.Month, 1);
            }

            var rows = _board.GetGlobal(since);

            litCount.Text = rows.Count == 0
                ? ""
                : (rows.Count == 1 ? "1 player" : rows.Count + " players");

            pnlEmpty.Visible = rows.Count == 0;
            pnlBoard.Visible = rows.Count > 0;
            rptBoard.DataSource = rows;
            rptBoard.DataBind();
        }

        protected void ddlRange_Changed(object sender, EventArgs e) { Bind(); }

        // Gold/silver/bronze colouring for the top three (see .rank-1/2/3 in Site.css).
        protected string RankClass(object rank)
        {
            int r = Convert.ToInt32(rank);
            return r <= 3 ? "rank rank-" + r : "rank";
        }
    }
}
