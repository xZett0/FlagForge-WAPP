using System;
using FlagForge.DAL;
using FlagForge.Helpers;

namespace FlagForge.Leaderboard
{
    // Public per-category ranking: a board for each category that has solvers.
    public partial class Category : BasePage
    {
        private const int TopPerCategory = 10;
        private readonly LeaderboardRepository _board = new LeaderboardRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Bind();
        }

        private void Bind()
        {
            var boards = _board.GetByCategory(TopPerCategory);
            pnlEmpty.Visible = boards.Count == 0;
            rptCategories.DataSource = boards;
            rptCategories.DataBind();
        }

        // Gold/silver/bronze colouring for the top three (see .rank-1/2/3 in Site.css).
        protected string RankClass(object rank)
        {
            int r = Convert.ToInt32(rank);
            return r <= 3 ? "rank rank-" + r : "rank";
        }
    }
}
