using System.Collections.Generic;

namespace cook_share.Models
{
    public class Recipe
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public decimal Rating { get; set; }
        public int PrepMinutes { get; set; }
        public int CookMinutes { get; set; }
        public List<string> Tags { get; set; } = new();

        // 篩選欄位
        public string Category { get; set; } = "";
        public string Difficulty { get; set; } = ""; // "簡單","中等","困難"

        // 新增：食材清單與影片連結
        public List<string> Ingredients { get; set; } = new();
        public string? VideoUrl { get; set; }
    }
}